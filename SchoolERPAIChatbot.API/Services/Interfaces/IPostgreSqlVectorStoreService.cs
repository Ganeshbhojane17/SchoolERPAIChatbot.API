using SchoolERPAIChatbot.API.Models.Vectors;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IPostgreSqlVectorStoreService
    {

        Task StoreDocumentChunksAsync(IReadOnlyList<DocumentVectorRecord> records,
            CancellationToken cancellationToken);

        Task<List<VectorSearchResult>> SearchSimilarAsync(float[] queryVector,
            int limit, CancellationToken cancellationToken);

        Task DeleteDocumentVectorsAsync(
            Guid documentId, CancellationToken cancellationToken);

    }
}
