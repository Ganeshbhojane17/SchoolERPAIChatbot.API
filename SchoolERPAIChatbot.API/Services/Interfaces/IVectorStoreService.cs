using SchoolERPAIChatbot.API.Models.Vectors;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IVectorStoreService
    {
        Task CreateCollectionAsync(CancellationToken cancellationToken);

        Task StoreVectorAsync(string text, float[] vector, CancellationToken cancellationToken);

        Task<List<string>> SearchSimilarAsync(float[] queryVector,
            int limit,CancellationToken cancellationToken);

        Task StoreDocumentChunkAsync(DocumentVectorRecord record, CancellationToken cancellationToken);
        Task StoreDocumentChunksAsync(IReadOnlyList<DocumentVectorRecord> records, CancellationToken cancellationToken);


        Task<List<VectorSearchResult>> SearchSimilarWithScoresAsync(float[] queryVector,
            int limit, CancellationToken cancellationToken);
        Task DeleteDocumentVectorsAsync(Guid documentId, CancellationToken cancellationToken);
    }
}
