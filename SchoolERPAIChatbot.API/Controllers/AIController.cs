using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolERPAIChatbot.API.Agents;
using SchoolERPAIChatbot.API.Models.Agents;
using SchoolERPAIChatbot.API.Models.Conversation;
using SchoolERPAIChatbot.API.Models.Rag;
using SchoolERPAIChatbot.API.Models.Requests;
using SchoolERPAIChatbot.API.Models.Responses;
using SchoolERPAIChatbot.API.Models.Vectors;
using SchoolERPAIChatbot.API.Services;
using SchoolERPAIChatbot.API.Services.Documents;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly ILogger<AIController> _logger;
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStoreService _vectorStoreService;
        private readonly IDocumentProcessingService _documentProcessingService;
        private readonly ITextChunkingService _textChunkingService;
        private readonly IPostgreSqlVectorStoreService _postgreSqlVectorStoreService;
        private readonly IRagChatService _ragChatService;
        private readonly SchoolErpAgent _schoolErpAgent;
        private readonly IConversationService _conversationService;

        public AIController(IAIService aiService, ILogger<AIController> logger, 
            IEmbeddingService embeddingService, IVectorStoreService vectorStoreService, 
            IDocumentProcessingService documentProcessingService, ITextChunkingService textChunkingService, 
            IPostgreSqlVectorStoreService postgreSqlVectorStoreService, IRagChatService ragChatService,
            SchoolErpAgent schoolErpAgent, IConversationService conversationService)
        {
            _aiService = aiService;
            _logger = logger;
            _embeddingService = embeddingService;
            _vectorStoreService = vectorStoreService;
            _documentProcessingService = documentProcessingService;
            _textChunkingService = textChunkingService;
            _postgreSqlVectorStoreService = postgreSqlVectorStoreService;
            _ragChatService = ragChatService;
            _schoolErpAgent = schoolErpAgent;
            _conversationService = conversationService;
        }

        [HttpPost("chat")]
        [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                string answer = await _aiService.GetChatResponseAsync(request.Message,
                        cancellationToken);

                var response = new ChatResponse
                {
                    Answer = answer
                };

                return Ok(response);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred while processing AI chat request.");

                return Problem(
                    title: "AI service error",
                    detail: "Unable to process your request.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("classify-question")]
        public async Task<IActionResult> ClassifyQuestion([FromBody] ChatRequest request,
                  CancellationToken cancellationToken)
        {
            try
            {
                AIIntentResponse result = await _aiService.ClassifyQuestionAsync(request.Message, cancellationToken);
                return Ok(result);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while classifying AI question.");

                return Problem(title: "AI classification failed",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("generate-embedding")]
        public async Task<IActionResult> GenerateEmbedding([FromBody] EmbeddingRequest request,
                   CancellationToken cancellationToken)
        {
            try
            {
                float[] vector = await _embeddingService.GenerateEmbeddingAsync(
                        request.Text, cancellationToken);

                var response = new EmbeddingResponse
                {
                    Model = "text-embedding-3-small",
                    Dimensions = vector.Length,
                    Preview = vector.Take(10).ToArray()
                };

                return Ok(response);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error generating text embedding.");

                return Problem(
                    title: "Embedding generation failed",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        // 1. Initialize Qdrant collection

        [HttpPost("vector/initialize")]
        public async Task<IActionResult> InitializeVectorCollection(
            CancellationToken cancellationToken)
        {
            await _vectorStoreService.CreateCollectionAsync(cancellationToken);

            return Ok(new
            {
                Message = "Vector collection created successfully."
            });
        }


        // 2. Generate embedding and store it in Qdrant

        [HttpPost("vector/store")]
        public async Task<IActionResult> StoreVector([FromBody] VectorStoreRequest request,
            CancellationToken cancellationToken)
        {
            float[] vector = await _embeddingService.GenerateEmbeddingAsync(
                    request.Text, cancellationToken);

            await _vectorStoreService.StoreVectorAsync(
                request.Text, vector, cancellationToken);

            return Ok(new
            {
                Message = "Document stored successfully.",
                Dimensions = vector.Length
            });
        }


        // 3. Generate query embedding and search Qdrant

        [HttpPost("vector/search")]
        public async Task<IActionResult> SearchVector([FromBody] VectorSearchRequest request,
             CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
                return BadRequest("Search query is required.");

            int topK = request.TopK <= 0 ? 5 : request.TopK;

            float[] queryVector = await _embeddingService.GenerateEmbeddingAsync(
                    request.Query, cancellationToken);

            var results = await _vectorStoreService.SearchSimilarWithScoresAsync(
                    queryVector, topK, cancellationToken);

            results = results.Where(x => x.Score >= 0.40f).ToList();

            return Ok(new
            {
                Query = request.Query,
                ResultCount = results.Count,
                Results = results
            });
        }

        [HttpPost("documents/extract")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> ExtractDocument(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)   
            {
                return BadRequest("Please upload a valid file.");
            }

            const long maxFileSize = 10 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                return BadRequest("Maximum file size is 10 MB.");
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".pdf" && extension != ".docx")
            {
                return BadRequest("Only PDF and DOCX files are supported.");
            }

            try
            {
                await using var stream = new MemoryStream();

                await file.CopyToAsync(stream, cancellationToken);

                stream.Position = 0;

                var extractedDocument = _documentProcessingService.ExtractDocument(
                        stream,
                        Path.GetFileName(file.FileName));

                if (extractedDocument.TotalSegments == 0)
                {
                    return BadRequest(
                        "No readable text was found. " +
                        "The document may be scanned or empty.");
                }

                var response = new DocumentExtractionResponse
                {
                    FileName = extractedDocument.FileName,
                    FileType = extractedDocument.FileType,
                    TotalSegments = extractedDocument.TotalSegments,
                    TotalCharacters = extractedDocument.Segments
                        .Sum(x => x.Text.Length),
                    Segments = extractedDocument.Segments
                };

                return Ok(response);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error extracting document.");

                return Problem(
                    title : "Document extraction failed",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("documents/chunk")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> ChunkDocument(IFormFile file,
                 [FromServices] IDocumentProcessingService documentProcessingService,
                 [FromServices] ITextChunkingService textChunkingService)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a valid document.");

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest("File size cannot exceed 10 MB.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".pdf" && extension != ".docx")
                return BadRequest("Only PDF and DOCX files are supported.");

            await using var stream = new MemoryStream();

            await file.CopyToAsync(stream);
            stream.Position = 0;

            var extractedDocument = documentProcessingService.ExtractDocument(
                    stream, file.FileName);

            var chunks = textChunkingService.CreateChunks(extractedDocument,
                maxCharacters: 2000, overlapCharacters: 200);

            return Ok(new
            {
                FileName = file.FileName,
                TotalChunks = chunks.Count,
                Chunks = chunks
            });
        }

        [HttpPost("documents/ingest")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> IngestDocument(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a valid document.");

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest("File size cannot exceed 10 MB.");

            var extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".pdf" && extension != ".docx")
                return BadRequest("Only PDF and DOCX files are supported.");

            try
            {
                await using var stream = new MemoryStream();

                await file.CopyToAsync(stream, cancellationToken);
                stream.Position = 0;

                var document = _documentProcessingService.ExtractDocument(
                    stream, Path.GetFileName(file.FileName));

                if (document.TotalSegments == 0)
                    return BadRequest("No readable text found.");

                //var chunks = _textChunkingService.CreateChunks(
                //    document,
                //    maxCharacters: 2000,
                //    overlapCharacters: 200);

                //if (chunks.Count == 0)
                //    return BadRequest("No chunks were generated.");

                Guid documentId = Guid.NewGuid();

                int storedCount = 0;

                //foreach (var chunk in chunks)
                //{
                //    float[] embedding =
                //        await _embeddingService.GenerateEmbeddingAsync(
                //            chunk.Content,
                //            cancellationToken);

                //    var record = new DocumentVectorRecord
                //    {
                //        DocumentId = documentId,
                //        DocumentName = chunk.DocumentName,
                //        ChunkNumber = chunk.ChunkNumber,
                //        PageNumber = chunk.PageNumber,
                //        Text = chunk.Content,
                //        Vector = embedding
                //    };

                //    await _vectorStoreService.StoreDocumentChunkAsync(
                //        record,
                //        cancellationToken);

                //    storedCount++;
                //}

                // Step 1: Create chunks
                var chunks = _textChunkingService.CreateChunks(document,
                    maxCharacters: 2000, overlapCharacters: 200);

                // Step 2: Extract text from all chunks
                var texts = chunks.Select(x => x.Content).ToList();

                // Step 3: Generate embeddings in batches
                var embeddings = await _embeddingService.GenerateEmbeddingsAsync(texts, cancellationToken);

                // Step 4: Combine chunks with their embeddings
                var records = chunks.Select((chunk, index) => new DocumentVectorRecord
                    {
                        DocumentId = documentId,
                        DocumentName = chunk.DocumentName,
                        ChunkNumber = chunk.ChunkNumber,
                        PageNumber = chunk.PageNumber,
                        Text = chunk.Content,
                        Vector = embeddings[index]
                    })
                    .ToList();

                // Step 5: Store all records in Qdrant in batches
                await _vectorStoreService.StoreDocumentChunksAsync(records, cancellationToken);

                storedCount = records.Count;
                return Ok(new
                {
                    Message = "Document ingested successfully.",
                    DocumentId = documentId,
                    FileName = document.FileName,
                    TotalChunks = chunks.Count,
                    StoredVectors = storedCount
                });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Document ingestion failed.");

                return Problem(
                    title: "Document ingestion failed",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("postgres/vector/search")]
        public async Task<IActionResult> SearchPostgreSqlVectors([FromBody] VectorSearchRequest request,
                    CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest("Query cannot be empty.");
            }

            var queryVector = await _embeddingService.GenerateEmbeddingAsync(
                    request.Query, cancellationToken);

            var results = await _postgreSqlVectorStoreService.SearchSimilarAsync(
                    queryVector, request.TopK, cancellationToken);

            return Ok(results);
        }

        [HttpPost("documents/ingest-postgres")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> IngestPostgresDocument(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a valid document.");

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest("File size cannot exceed 10 MB.");

            var extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".pdf" && extension != ".docx")
                return BadRequest("Only PDF and DOCX files are supported.");

            try
            {
                await using var stream = new MemoryStream();

                await file.CopyToAsync(stream, cancellationToken);
                stream.Position = 0;

                var document = _documentProcessingService.ExtractDocument(
                    stream, Path.GetFileName(file.FileName));

                if (document.TotalSegments == 0)
                    return BadRequest("No readable text found.");
                Guid documentId = Guid.NewGuid();

                int storedCount = 0;
                // Step 1: Create chunks
                var chunks = _textChunkingService.CreateChunks(document,
                    maxCharacters: 2000, overlapCharacters: 200);

                // Step 2: Extract text from all chunks
                var texts = chunks.Select(x => x.Content).ToList();

                // Step 3: Generate embeddings in batches
                var embeddings = await _embeddingService.GenerateEmbeddingsAsync(texts, cancellationToken);

                // Step 4: Combine chunks with their embeddings
                var records = chunks.Select((chunk, index) => new DocumentVectorRecord
                {
                    DocumentId = documentId,
                    DocumentName = chunk.DocumentName,
                    ChunkNumber = chunk.ChunkNumber,
                    PageNumber = chunk.PageNumber,
                    Text = chunk.Content,
                    Vector = embeddings[index]
                })
                    .ToList();

                // Step 5: Store all records in Qdrant in batches
                await _postgreSqlVectorStoreService.StoreDocumentChunksAsync(records, cancellationToken);

                storedCount = records.Count;
                return Ok(new
                {
                    Message = "Document ingested successfully.",
                    DocumentId = documentId,
                    FileName = document.FileName,
                    TotalChunks = chunks.Count,
                    StoredVectors = storedCount
                });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Document ingestion failed.");

                return Problem(
                    title: "Document ingestion failed",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("postgres/documents/{documentId:guid}")]
        public async Task<IActionResult> DeletePostgreSqlDocument(Guid documentId,
             CancellationToken cancellationToken)
        {
            await _postgreSqlVectorStoreService.DeleteDocumentVectorsAsync(
                documentId, cancellationToken);

            return Ok(new
            {
                Message = "Document vectors deleted successfully.",
                DocumentId = documentId
            });
        }

        [HttpPost("rag/ask")]
        public async Task<IActionResult> AskRagQuestion([FromBody] RagChatRequest request,
            CancellationToken cancellationToken)
        {
            if(string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Question can not be empty");
            }

            var response = await _ragChatService.AskQuestionAsync(request, cancellationToken);
            return Ok(response);
        }


        [HttpPost("agent/ask")]
        public async Task<IActionResult> AskAgent([FromBody] AgentChatRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Question cannot be empty.");
            }

            string answer = await _schoolErpAgent.AskAsync(request.Question,
                Array.Empty<ChatHistoryMessage>(), cancellationToken);

            return Ok(new
            {
                Question = request.Question,
                Answer = answer
            });
        }

        [HttpPost("conversations")]
        public async Task<IActionResult> CreateConversation([FromBody] CreateConversationRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            // 1. Create conversation
            Guid conversationId = await _conversationService.CreateConversationAsync(
                    request.Message, cancellationToken);

            // 2. Save user message
            await _conversationService.SaveMessageAsync(conversationId,
                "User", request.Message, cancellationToken);

            // 3. First message has no previous history
            var history = Array.Empty<ChatHistoryMessage>();

            // 4. Get AI response
            string answer = await _schoolErpAgent.AskAsync(request.Message, history,
                cancellationToken);

            // 5. Save AI response
            await _conversationService.SaveMessageAsync(
                conversationId, "Assistant", answer, cancellationToken);

            // 6. Return response
            return Ok(new ConversationChatResponse
            {
                ConversationId = conversationId,
                Question = request.Message,
                Answer = answer
            });
        }

        [HttpPost("conversations/{conversationId:guid}/messages")]
        public async Task<IActionResult> SendConversationMessage(
           Guid conversationId, [FromBody] SendConversationMessageRequest request,
           CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            // 1. Verify conversation exists
            var conversation = await _conversationService.GetConversationAsync(
                    conversationId, cancellationToken);

            if (conversation is null)
            {
                return NotFound("Conversation not found.");
            }

            // 2. Load previous messages BEFORE saving current message
            var previousMessages = await _conversationService.GetMessagesAsync(
                    conversationId, cancellationToken);

            // 3. Convert database messages to agent history
            var history = previousMessages.Select(message => new ChatHistoryMessage
                {
                    Role = message.Role,
                    Content = message.Content
                })
                .ToList();

            // 4. Save current user message
            await _conversationService.SaveMessageAsync(
                conversationId, "User", request.Message, cancellationToken);

            // 5. Call agent with previous history
            string answer = await _schoolErpAgent.AskAsync(
                request.Message, history,cancellationToken);

            // 6. Save assistant response
            await _conversationService.SaveMessageAsync(
                conversationId, "Assistant", answer, cancellationToken);

            // 7. Return response
            return Ok(new ConversationChatResponse
            {
                ConversationId = conversationId,
                Question = request.Message,
                Answer = answer
            });
        }

        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations(CancellationToken cancellationToken)
        {
            var conversations = await _conversationService.GetRecentConversationsAsync(
                    null, cancellationToken);

            var result = conversations.Select(conversation =>
                new ConversationListItem
                {
                    ConversationId = conversation.ConversationId,
                    Title = conversation.Title,
                    UpdatedAt = conversation.UpdatedAt
                });

            return Ok(result);
        }

        [HttpGet("conversations/{conversationId:guid}/messages")]
        public async Task<IActionResult> GetConversationMessages(
               Guid conversationId, CancellationToken cancellationToken)
        {
            var conversation = await _conversationService.GetConversationAsync(
                    conversationId, cancellationToken);

            if (conversation is null)
            {
                return NotFound("Conversation not found.");
            }

            var messages = await _conversationService.GetMessagesAsync(
                    conversationId, cancellationToken);

            return Ok(messages);
        }

        [HttpPost("conversations/test")]
        public async Task<IActionResult> TestConversation([FromServices] IConversationService conversationService,
                CancellationToken cancellationToken)
        {
            var conversationId = await conversationService.CreateConversationAsync(
                    "Show attendance for student 101", cancellationToken);

            await conversationService.SaveMessageAsync(
                conversationId,
                "User",
                "Show attendance for student 101",
                cancellationToken);

            await conversationService.SaveMessageAsync(
                conversationId,
                "Assistant",
                "Which month would you like?",
                cancellationToken);

            var messages =
                await conversationService.GetMessagesAsync(
                    conversationId,
                    cancellationToken);

            return Ok(new
            {
                ConversationId = conversationId,
                Messages = messages
            });
        }


        [HttpPut("conversations/{conversationId:guid}/messages/{messageId:long}")]
        public async Task<IActionResult> EditConversationMessage(
            Guid conversationId, long messageId, [FromBody] EditConversationMessageRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            // 1. Verify conversation exists.
            var conversation = await _conversationService.GetConversationAsync(
                    conversationId, cancellationToken);

            if (conversation is null)
            {
                return NotFound("Conversation not found.");
            }

            // 2. Load existing messages.
            var messages = await _conversationService.GetMessagesAsync(
                    conversationId, cancellationToken);

            // 3. Find the message being edited.
            var targetIndex = messages.ToList().FindIndex(
                message => message.MessageId == messageId);

            if (targetIndex < 0 ||
                messages[targetIndex].Role != "User")
            {
                return BadRequest(
                    "The selected user message cannot be edited.");
            }

            // 4. Build history containing only messages before
            //    the selected message.
            var history = messages
                .Take(targetIndex)
                .Select(message => new ChatHistoryMessage
                {
                    Role = message.Role,
                    Content = message.Content
                })
                .ToList();

            // 5. Generate a new AI response BEFORE modifying the database.
            string answer = await _schoolErpAgent.AskAsync(
                request.Message, history, cancellationToken);

            // 6. Replace the selected message and all subsequent messages.
            await _conversationService.ReplaceMessagesFromAsync(
                conversationId, messageId, request.Message, answer, cancellationToken);

            // 7. Return updated response.
            return Ok(new ConversationChatResponse
            {
                ConversationId = conversationId,
                Question = request.Message,
                Answer = answer
            });
        }

        [HttpDelete("conversations/{conversationId:guid}")]
        public async Task<IActionResult> DeleteConversation(Guid conversationId,
            CancellationToken cancellationToken)
        {
            var conversation = await _conversationService.GetConversationAsync(
                    conversationId, cancellationToken);

            if (conversation is null)
            {
                return NotFound("Conversation not found.");
            }

            await _conversationService.DeleteConversationAsync(
                conversationId, cancellationToken);

            return NoContent();
        }
    }
}
