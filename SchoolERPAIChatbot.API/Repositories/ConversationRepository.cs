
using Dapper;
using Microsoft.Data.SqlClient;
using SchoolERPAIChatbot.API.Models;
using SchoolERPAIChatbot.API.Models.Conversation;
using System.Data;

namespace SchoolERPAIChatbot.API.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly IConfiguration _configuration;
    private readonly IDbConnection _dbConnection;

    public ConversationRepository(IConfiguration configuration, IDbConnection dbConnection)
    {
        _configuration = configuration;
        _dbConnection = dbConnection;
    }


    public async Task CreateConversationAsync(
        Conversation conversation,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.Conversations
            (
                ConversationId,
                UserId,
                Title
            )
            VALUES
            (
                @ConversationId,
                @UserId,
                @Title
            );
            """;

        await _dbConnection.ExecuteAsync(
            new CommandDefinition(
                sql,
                conversation,
                cancellationToken: cancellationToken));
    }

    public async Task AddMessageAsync(
        ConversationMessage message,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.ConversationMessages
            (
                ConversationId,
                Role,
                Content
            )
            VALUES
            (
                @ConversationId,
                @Role,
                @Content
            );

            UPDATE dbo.Conversations
            SET UpdatedAt = SYSUTCDATETIME()
            WHERE ConversationId = @ConversationId;
            """;

        await _dbConnection.ExecuteAsync(
            new CommandDefinition(
                sql,
                message,
                cancellationToken: cancellationToken));
    }

    public async Task<Conversation?> GetConversationAsync(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                ConversationId,
                UserId,
                Title,
                CreatedAt,
                UpdatedAt
            FROM dbo.Conversations
            WHERE ConversationId = @ConversationId;
            """;

        return await _dbConnection.QuerySingleOrDefaultAsync<Conversation>(
            new CommandDefinition(
                sql,
                new { ConversationId = conversationId },
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                MessageId,
                ConversationId,
                Role,
                Content,
                CreatedAt
            FROM dbo.ConversationMessages
            WHERE ConversationId = @ConversationId
            ORDER BY MessageId ASC;
            """;

        var messages =
            await _dbConnection.QueryAsync<ConversationMessage>(
                new CommandDefinition(
                    sql,
                    new { ConversationId = conversationId },
                    cancellationToken: cancellationToken));

        return messages.ToList();
    }

    public async Task<IReadOnlyList<Conversation>>GetRecentConversationsAsync(
            string? userId, int take, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT TOP (@Take)
                ConversationId,
                UserId,
                Title,
                CreatedAt,
                UpdatedAt
            FROM dbo.Conversations
            WHERE
                (@UserId IS NULL AND UserId IS NULL)
                OR UserId = @UserId
            ORDER BY UpdatedAt DESC;
            """;

        var conversations = await _dbConnection.QueryAsync<Conversation>(
                new CommandDefinition(
                    sql,
                    new
                    {
                        UserId = userId,
                        Take = take
                    },
                    cancellationToken: cancellationToken));

        return conversations.ToList();
    }


    public async Task ReplaceMessagesFromAsync(Guid conversationId, long messageId,
        string updatedContent, string assistantResponse, CancellationToken cancellationToken)
    {
        const string sql = """
        SET XACT_ABORT ON;

        BEGIN TRANSACTION;

        -- Delete the selected message and everything after it.
        DELETE FROM dbo.ConversationMessages
        WHERE ConversationId = @ConversationId
          AND MessageId >= @MessageId;

        -- Insert the edited user message.
        INSERT INTO dbo.ConversationMessages
        (
            ConversationId,
            Role,
            Content
        )
        VALUES
        (
            @ConversationId,
            'User',
            @UpdatedContent
        );

        -- Insert the newly generated assistant response.
        INSERT INTO dbo.ConversationMessages
        (
            ConversationId,
            Role,
            Content
        )
        VALUES
        (
            @ConversationId,
            'Assistant',
            @AssistantResponse
        );

        -- Update last activity.
        UPDATE dbo.Conversations
        SET UpdatedAt = SYSUTCDATETIME()
        WHERE ConversationId = @ConversationId;

        COMMIT TRANSACTION;
        """;
        await _dbConnection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    ConversationId = conversationId,
                    MessageId = messageId,
                    UpdatedContent = updatedContent,
                    AssistantResponse = assistantResponse
                },
                cancellationToken: cancellationToken));
    }


    public async Task DeleteConversationAsync(Guid conversationId, CancellationToken cancellationToken)
    {
        const string sql = """
        SET XACT_ABORT ON;

        BEGIN TRANSACTION;

        DELETE FROM dbo.ConversationMessages
        WHERE ConversationId = @ConversationId;

        DELETE FROM dbo.Conversations
        WHERE ConversationId = @ConversationId;

        COMMIT TRANSACTION;
        """;

        await _dbConnection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { ConversationId = conversationId },
                cancellationToken: cancellationToken));
    }


}
