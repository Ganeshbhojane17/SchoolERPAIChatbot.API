
using Dapper;
using Microsoft.Data.SqlClient;
using SchoolERPAIChatbot.API.Models.Documents;
using SchoolERPAIChatbot.API.Repositories.Interfaces;

namespace SchoolERPAIChatbot.API.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly IConfiguration _configuration;

    public DocumentRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private SqlConnection CreateConnection()
    {
        string? connectionString = _configuration.GetConnectionString("SchoolErpDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "SQL Server connection string is missing.");
        }

        return new SqlConnection(connectionString);
    }

    // 1. Create document metadata
    public async Task CreateAsync(DocumentMetadata document, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.KnowledgeDocuments
            (
                DocumentId,
                DocumentName,
                FileType,
                FileSize,
                StoragePath,
                Status,
                TotalChunks,
                ErrorMessage,
                UploadedBy,
                CreatedAt,
                UpdatedAt
            )
            VALUES
            (
                @DocumentId,
                @DocumentName,
                @FileType,
                @FileSize,
                @StoragePath,
                @Status,
                @TotalChunks,
                @ErrorMessage,
                @UploadedBy,
                SYSUTCDATETIME(),
                SYSUTCDATETIME()
            );
            """;

        using var connection = CreateConnection();

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                document,
                cancellationToken: cancellationToken));
    }

    // 2. Get document by ID
    public async Task<DocumentMetadata?> GetByIdAsync(
        Guid documentId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT *
            FROM dbo.KnowledgeDocuments
            WHERE DocumentId = @DocumentId;
            """;

        using var connection = CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<DocumentMetadata>(
            new CommandDefinition(
                sql,
                new { DocumentId = documentId },
                cancellationToken: cancellationToken));
    }

    // 3. Get all documents
    public async Task<List<DocumentMetadata>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT *
            FROM dbo.KnowledgeDocuments
            ORDER BY CreatedAt DESC;
            """;

        using var connection = CreateConnection();

        var documents = await connection.QueryAsync<DocumentMetadata>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return documents.ToList();
    }

    // 4. Update document metadata
    public async Task UpdateAsync(
        DocumentMetadata document,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.KnowledgeDocuments
            SET
                DocumentName = @DocumentName,
                FileType = @FileType,
                FileSize = @FileSize,
                StoragePath = @StoragePath,
                Status = @Status,
                TotalChunks = @TotalChunks,
                ErrorMessage = @ErrorMessage,
                UpdatedAt = SYSUTCDATETIME()
            WHERE DocumentId = @DocumentId;
            """;

        using var connection = CreateConnection();

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                document,
                cancellationToken: cancellationToken));
    }

    // 5. Delete document metadata
    public async Task DeleteAsync(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            DELETE FROM dbo.KnowledgeDocuments
            WHERE DocumentId = @DocumentId;
            """;

        using var connection = CreateConnection();

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { DocumentId = documentId },
                cancellationToken: cancellationToken));
    }
}
