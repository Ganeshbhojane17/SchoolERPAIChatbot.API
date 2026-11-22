
using Npgsql;
using Pgvector;
using SchoolERPAIChatbot.API.Models.Vectors;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services
{
    public class PostgreSqlVectorStoreService : IPostgreSqlVectorStoreService
    {
        private readonly NpgsqlDataSource _dataSource;
        public PostgreSqlVectorStoreService(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        // 1. Store document chunks and their embeddings
        public async Task StoreDocumentChunksAsync(IReadOnlyList<DocumentVectorRecord> records,
            CancellationToken cancellationToken)
        {
            if (records == null || records.Count == 0)
            {
                throw new ArgumentException("Records cannot be empty.", nameof(records));
            }

            foreach (var record in records)
            {
                if (record.Vector == null || record.Vector.Length != 1536)
                {
                    throw new ArgumentException(
                        "Every embedding must contain 1536 dimensions.");
                }
            }

            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);

            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                const string sql = """
                    INSERT INTO document_embeddings
                    (
                        document_id,
                        document_name,
                        chunk_number,
                        page_number,
                        content,
                        embedding
                    )
                    VALUES ($1, $2, $3, $4, $5, $6)
                    ON CONFLICT (document_id, chunk_number)
                    DO UPDATE SET
                        document_name = EXCLUDED.document_name,
                        page_number = EXCLUDED.page_number,
                        content = EXCLUDED.content,
                        embedding = EXCLUDED.embedding;
                    """;

                foreach (var record in records)
                {
                    await using var command = new NpgsqlCommand(sql, connection, transaction);
                    command.Parameters.AddWithValue(record.DocumentId);
                    command.Parameters.AddWithValue(record.DocumentName);
                    command.Parameters.AddWithValue(record.ChunkNumber);
                    command.Parameters.AddWithValue((object?)record.PageNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue(record.Text);
                    command.Parameters.AddWithValue(new Vector(record.Vector));

                    await command.ExecuteNonQueryAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        // 2. Search for semantically similar chunks
        public async Task<List<VectorSearchResult>> SearchSimilarAsync(
            float[] queryVector, int limit, CancellationToken cancellationToken)
        {
            if (queryVector == null || queryVector.Length != 1536)
            {
                throw new ArgumentException("Query vector must contain 1536 dimensions.");
            }

            if (limit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limit));
            }

            const string sql = """
                SELECT
                    document_id,
                    document_name,
                    chunk_number,
                    page_number,
                    content,
                    embedding <=> $1 AS distance
                FROM document_embeddings
                
                ORDER BY embedding <=> $1
                LIMIT $2;
                """;

            var results = new List<VectorSearchResult>();

            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue(new Vector(queryVector));
            command.Parameters.AddWithValue(limit);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                double distance = reader.GetDouble(5);

                results.Add(new VectorSearchResult
                {
                    DocumentId = reader.GetGuid(0),
                    DocumentName = reader.GetString(1),
                    ChunkNumber = reader.GetInt32(2),
                    PageNumber = reader.IsDBNull(3)
                        ? null
                        : reader.GetInt32(3),
                    Text = reader.GetString(4),
                    Score = 1 - distance
                });
            }

            return results;
        }

        // 3. Delete all chunks belonging to a document
        public async Task DeleteDocumentVectorsAsync(Guid documentId, CancellationToken cancellationToken)
        {
            const string sql = """
                DELETE FROM document_embeddings
                WHERE document_id = $1;
                """;

            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue(documentId);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
