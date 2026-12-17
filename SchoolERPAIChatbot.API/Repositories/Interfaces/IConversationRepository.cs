
using SchoolERPAIChatbot.API.Models;
using SchoolERPAIChatbot.API.Models.Conversation;

namespace SchoolERPAIChatbot.API.Repositories;

public interface IConversationRepository
{
    Task CreateConversationAsync(Conversation conversation, CancellationToken cancellationToken);

    Task AddMessageAsync(ConversationMessage message, CancellationToken cancellationToken);

    Task<Conversation?> GetConversationAsync(Guid conversationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(
        Guid conversationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Conversation>> GetRecentConversationsAsync(
        string? userId, int take, CancellationToken cancellationToken);

    Task ReplaceMessagesFromAsync(Guid conversationId, long messageId,
        string updatedContent, string assistantResponse, CancellationToken cancellationToken);

    Task DeleteConversationAsync(Guid conversationId, CancellationToken cancellationToken);
}
