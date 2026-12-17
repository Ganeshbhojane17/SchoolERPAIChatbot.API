using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Repositories.Interfaces
{
    public interface IDocumentRepository
    {
        Task CreateAsync(DocumentMetadata document, CancellationToken cancellationToken);

        Task<DocumentMetadata?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken);

        Task<List<DocumentMetadata>> GetAllAsync(CancellationToken cancellationToken);

        Task UpdateAsync(DocumentMetadata document, CancellationToken cancellationToken);

        Task DeleteAsync(Guid documentId, CancellationToken cancellationToken);
    }
}
