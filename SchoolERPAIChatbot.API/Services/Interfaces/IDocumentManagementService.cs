using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IDocumentManagementService
    {
        Task<DocumentMetadata> UploadAsync(IFormFile file,
           string? uploadedBy, CancellationToken cancellationToken);

        Task<List<DocumentMetadata>> GetAllAsync(CancellationToken cancellationToken);

        Task<DocumentMetadata?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken);

        Task DeleteAsync(Guid documentId, CancellationToken cancellationToken);
    }
}
