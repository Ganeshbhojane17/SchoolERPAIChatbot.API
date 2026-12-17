
using SchoolERPAIChatbot.API.Models;
using SchoolERPAIChatbot.API.Models.Conversation;
using SchoolERPAIChatbot.API.Repositories;

namespace SchoolERPAIChatbot.API.Services;

public class ConversationService : IConversationService
{
    private readonly IConversationRepository _repository;

    public ConversationService(
        IConversationRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateConversationAsync(
        string firstMessage, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(firstMessage))
        {
            throw new ArgumentException(
                "First message cannot be empty.");
        }

        var conversation = new Conversation
        {
            ConversationId = Guid.NewGuid(),
            UserId = null, // Demo only; replace with authenticated user ID.
            Title = GenerateTitle(firstMessage)
        };

        await _repository.CreateConversationAsync(
            conversation,
            cancellationToken);

        return conversation.ConversationId;
    }

    public async Task SaveMessageAsync(
        Guid conversationId,
        string role,
        string content,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "Message content cannot be empty.");
        }

        if (role != "User" && role != "Assistant")
        {
            throw new ArgumentException(
                "Invalid message role.");
        }

        var conversation = await _repository.GetConversationAsync(
            conversationId,
            cancellationToken);

        if (conversation is null)
        {
            throw new KeyNotFoundException(
                "Conversation was not found.");
        }

        var message = new ConversationMessage
        {
            ConversationId = conversationId,
            Role = role,
            Content = content
        };

        await _repository.AddMessageAsync(
            message,
            cancellationToken);
    }

    public Task<Conversation?> GetConversationAsync(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        return _repository.GetConversationAsync(
            conversationId,
            cancellationToken);
    }

    public Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        return _repository.GetMessagesAsync(
            conversationId,
            cancellationToken);
    }

    public Task<IReadOnlyList<Conversation>>
        GetRecentConversationsAsync(
            string? userId,
            CancellationToken cancellationToken)
    {
        return _repository.GetRecentConversationsAsync(
            userId,
            50,
            cancellationToken);
    }

    private static string GenerateTitle(string message)
    {
        const int maxLength = 60;

        var title = message.Trim();

        if (title.Length <= maxLength)
        {
            return title;
        }

        return title[..maxLength].TrimEnd() + "...";
    }

    public async Task ReplaceMessagesFromAsync(Guid conversationId, long messageId,
       string updatedContent, string assistantResponse, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(updatedContent))
        {
            throw new ArgumentException(
                "Updated message cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(assistantResponse))
        {
            throw new ArgumentException(
                "Assistant response cannot be empty.");
        }

        var conversation = await _repository.GetConversationAsync(
                conversationId, cancellationToken);

        if (conversation is null)
        {
            throw new KeyNotFoundException(
                "Conversation not found.");
        }

        var messages = await _repository.GetMessagesAsync(
                conversationId, cancellationToken);

        var targetMessage = messages.FirstOrDefault(
            message => message.MessageId == messageId);

        if (targetMessage is null || targetMessage.Role != "User")
        {
            throw new ArgumentException(
                "The selected user message was not found.");
        }

        await _repository.ReplaceMessagesFromAsync(conversationId, messageId,
            updatedContent, assistantResponse, cancellationToken);
    }

    public async Task DeleteConversationAsync(Guid conversationId, CancellationToken cancellationToken)
    {
        var conversation = await _repository.GetConversationAsync(
                conversationId, cancellationToken);

        if (conversation is null)
        {
            throw new KeyNotFoundException("Conversation not found.");
        }

        await _repository.DeleteConversationAsync(conversationId, cancellationToken);
    }
}
