using SchoolERPAIChatbot.API.Models.Rag;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IRagChatService
    {
        Task<RagChatResponse> AskQuestionAsync(RagChatRequest request,
            CancellationToken cancellationToken);
    }
}
