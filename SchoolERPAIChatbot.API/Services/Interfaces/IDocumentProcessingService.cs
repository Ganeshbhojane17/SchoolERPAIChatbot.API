using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IDocumentProcessingService
    {
        ExtractedDocument ExtractDocument(Stream stream, string fileName);
    }
}
