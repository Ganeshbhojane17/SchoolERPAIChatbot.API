using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface ITextChunkingService
    {
        List<DocumentChunk> CreateChunks(ExtractedDocument document, int maxCharacters = 2000,
              int overlapCharacters = 200);
    }
}
