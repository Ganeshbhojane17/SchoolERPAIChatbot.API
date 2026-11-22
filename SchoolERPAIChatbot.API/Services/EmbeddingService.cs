
using OpenAI.Embeddings;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly EmbeddingClient _embeddingClient;

        public EmbeddingService(EmbeddingClient embeddingClient)
        {
            _embeddingClient = embeddingClient;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(
                    "Text cannot be empty.", nameof(text));
            }

            OpenAIEmbedding embedding =await _embeddingClient.GenerateEmbeddingAsync(
                    text, cancellationToken: cancellationToken);

            return embedding.ToFloats().ToArray();
        }

        public async Task<List<float[]>> GenerateEmbeddingsAsync(
            IReadOnlyList<string> texts, CancellationToken cancellationToken)
        {
            if (texts == null || texts.Count == 0)
            {
                throw new ArgumentException("Texts cannot be empty.");
            }

            if (texts.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException(
                    "Text inputs cannot be empty.");
            }

            const int batchSize = 20;

            var result = new List<float[]>(texts.Count);

            for (int i = 0; i < texts.Count; i += batchSize)
            {
                var batch = texts
                    .Skip(i)
                    .Take(batchSize)
                    .ToList();

                // One API request for the entire batch.
                OpenAIEmbeddingCollection response = await _embeddingClient.GenerateEmbeddingsAsync(
                        batch, cancellationToken: cancellationToken);

                // Preserve the original input order.
                foreach (OpenAIEmbedding embedding in response)
                {
                    result.Add(embedding.ToFloats().ToArray());
                }

                if (result.Count < i + batch.Count)
                {
                    throw new InvalidOperationException(
                        "Embedding count does not match input count.");
                }
            }

            return result;
        }
    }
}
