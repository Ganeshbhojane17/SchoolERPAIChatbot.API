
using SchoolERPAIChatbot.API.Models;
using SchoolERPAIChatbot.API.Models.Conversation;

namespace SchoolERPAIChatbot.API.Services;

public interface IConversationService
{
    Task<Guid> CreateConversationAsync(
        string firstMessage,
        CancellationToken cancellationToken);

    Task SaveMessageAsync(
        Guid conversationId,
        string role,
        string content,
        CancellationToken cancellationToken);

    Task<Conversation?> GetConversationAsync(
        Guid conversationId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(
        Guid conversationId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Conversation>> GetRecentConversationsAsync(
        string? userId,
        CancellationToken cancellationToken);

    Task ReplaceMessagesFromAsync(Guid conversationId,long messageId,
       string updatedContent, string assistantResponse, CancellationToken cancellationToken);

    Task DeleteConversationAsync(Guid conversationId,
        CancellationToken cancellationToken);
}
