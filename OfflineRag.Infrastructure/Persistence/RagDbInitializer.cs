using Microsoft.Data.Sqlite;

namespace OfflineRag.Infrastructure.Persistence
{
    /// <summary>
    /// Ensures the SQLite database schema exists.
    /// This is Phase 0 only (text chunks + embeddings).
    /// </summary>
    public static class RagDbInitializer
    {
        /// <summary>
        /// Creates required tables if they do not already exist.
        /// </summary>
        /// <param name="connectionString">
        /// This string contains the connection 
        /// settings required to connect to the SQLite database.
        /// </param>
        /// <remarks>
        /// Indices are created for the document ID and page columns 
        /// to enhance the performance of queries that involve filtering,
        /// sorting, or accessing data
        /// </remarks>
        public static async Task EnsureCreatedAsync(string connectionString, CancellationToken ct = default)
        {
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync(ct);

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            CREATE TABLE IF NOT EXISTS chunks (
            chunk_id     TEXT PRIMARY KEY,
            doc_id       TEXT NOT NULL,
            page         INTEGER NOT NULL,
            start_offset INTEGER NOT NULL,
            end_offset   INTEGER NOT NULL,
            text         TEXT NOT NULL,
            embedding    BLOB NOT NULL
            );

            CREATE INDEX IF NOT EXISTS idx_chunks_doc_page
            ON chunks(doc_id, page);
            """;

            await cmd.ExecuteNonQueryAsync(ct);
        }

    }
}
