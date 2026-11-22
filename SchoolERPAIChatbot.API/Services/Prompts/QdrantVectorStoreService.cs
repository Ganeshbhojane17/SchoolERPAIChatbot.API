using System.Security.Cryptography;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using SchoolERPAIChatbot.API.Models.Vectors;
using SchoolERPAIChatbot.API.Services.Interfaces;
using static Qdrant.Client.Grpc.Conditions;

namespace SchoolERPAIChatbot.API.Services;

public class QdrantVectorStoreService : IVectorStoreService
{
    private readonly QdrantClient _client;
    private readonly IConfiguration _configuration;

    public QdrantVectorStoreService(
        QdrantClient client,
        IConfiguration configuration)
    {
        _client = client;
        _configuration = configuration;
    }

    private string CollectionName =>
        _configuration["Qdrant:CollectionName"]
        ?? "schoolerp_policies";

    public async Task CreateCollectionAsync(
        CancellationToken cancellationToken)
    {
        int vectorSize =
            _configuration.GetValue<int>("Qdrant:VectorSize");

        await _client.CreateCollectionAsync(
            collectionName: CollectionName,
            vectorsConfig: new VectorParams
            {
                Size = (ulong)vectorSize,
                Distance = Distance.Cosine
            },
            cancellationToken: cancellationToken);
    }

    // Existing manual storage method
    public async Task StoreVectorAsync(
        string text,
        float[] vector,
        CancellationToken cancellationToken)
    {
        var point = new PointStruct
        {
            Id = Guid.NewGuid(),
            Vectors = vector,
            Payload =
            {
                ["text"] = text,
                ["source"] = "manual-input",
                ["category"] = "SchoolPolicy"
            }
        };

        await _client.UpsertAsync(
            collectionName: CollectionName,
            points: new List<PointStruct> { point },
            cancellationToken: cancellationToken);
    }

    // New document chunk storage method
    public async Task StoreDocumentChunkAsync(DocumentVectorRecord record, CancellationToken cancellationToken)
    {
        var pointId = GeneratePointId(record.DocumentId, record.ChunkNumber);

        var point = new PointStruct
        {
            Id = pointId,
            Vectors = record.Vector,
            Payload =
            {
                ["text"] = record.Text,
                ["documentId"] = record.DocumentId.ToString(),
                ["documentName"] = record.DocumentName,
                ["chunkNumber"] = record.ChunkNumber,
                ["source"] = "uploaded-document",
                ["category"] = "SchoolPolicy"
            }
        };

        if (record.PageNumber.HasValue)
        {
            point.Payload["pageNumber"] =
                record.PageNumber.Value;
        }

        await _client.UpsertAsync(
            collectionName: CollectionName,
            points: new List<PointStruct> { point },
            cancellationToken: cancellationToken);
    }

    public async Task StoreDocumentChunksAsync(IReadOnlyList<DocumentVectorRecord> records, CancellationToken cancellationToken)
    {
        var points = records.Select(record =>
        {
            var point = new PointStruct
            {
                Id = GeneratePointId(record.DocumentId, record.ChunkNumber),
                Vectors = record.Vector,
                Payload =
            {
                ["text"] = record.Text,
                ["documentId"] = record.DocumentId.ToString(),
                ["documentName"] = record.DocumentName,
                ["chunkNumber"] = record.ChunkNumber,
                ["source"] = "uploaded-document",
                ["category"] = "SchoolPolicy"
            }
            };

            if (record.PageNumber.HasValue)
            {
                point.Payload["pageNumber"] = record.PageNumber.Value;
            }

            return point;
        }).ToList();

        await _client.UpsertAsync(
            collectionName: CollectionName,
            points: points,
            cancellationToken: cancellationToken);
    }

    // Existing search method
    public async Task<List<string>> SearchSimilarAsync(
        float[] queryVector,
        int limit,
        CancellationToken cancellationToken)
    {
        var results = await _client.SearchAsync(
            collectionName: CollectionName,
            vector: queryVector,
            limit: (ulong)limit,
            cancellationToken: cancellationToken);

        return results
            .Where(x => x.Payload.ContainsKey("text"))
            .Select(x => x.Payload["text"].StringValue)
            .ToList();
    }

    // New search method with metadata and score
    public async Task<List<VectorSearchResult>> SearchSimilarWithScoresAsync(
            float[] queryVector, int limit, CancellationToken cancellationToken)
    {
        var results = await _client.SearchAsync(
            collectionName: CollectionName,
            vector: queryVector,
            limit: (ulong)limit,
            cancellationToken: cancellationToken);

        return results
            .Where(x => x.Payload.ContainsKey("text"))
            .Select(x => new VectorSearchResult
            {
                Text = x.Payload["text"].StringValue,

                DocumentId = Guid.TryParse(
                    x.Payload.TryGetValue("documentId", out var id)
                        ? id.StringValue
                        : null,
                    out var documentId)
                    ? documentId
                    : Guid.Empty,

                DocumentName =
                    x.Payload.TryGetValue("documentName", out var name)
                        ? name.StringValue
                        : string.Empty,

                ChunkNumber =
                    x.Payload.TryGetValue("chunkNumber", out var chunk)
                        ? (int)chunk.IntegerValue
                        : 0,

                PageNumber =
                    x.Payload.TryGetValue("pageNumber", out var page)
                        ? (int)page.IntegerValue
                        : null,

                Score = x.Score
            })
            .ToList();
    }

    // Generate a repeatable point ID for each document chunk.
    private static Guid GeneratePointId(Guid documentId, int chunkNumber)
    {
        string input = $"{documentId}:{chunkNumber}";

        byte[] hash = SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(input));

        return new Guid(hash.AsSpan(0, 16));
    }

    public async Task DeleteDocumentVectorsAsync(Guid documentId, CancellationToken cancellationToken)
    {
        await _client.DeleteAsync(
            collectionName: CollectionName,
            filter: MatchKeyword("documentId", documentId.ToString()), cancellationToken: cancellationToken);
    }
}