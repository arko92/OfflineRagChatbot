using OfflineRag.Application.Models;
using OfflineRag.Domain.ValueObjects;
using OfflineRag.Infrastructure.Persistence;
using OfflineRag.Infrastructure.Tests.Utilities;
using OfflineRag.Infrastructure.VectoreStore;

namespace OfflineRag.Infrastructure.Tests
{
    /// <summary>
    /// It validates the following
    /// 1. schema created
    /// 2. upsert inserts
    /// 3. upsert updates (idempotent)
    /// 4. search returns top-k sorted by similarity
    /// </summary>
    [TestFixture]
    public class SqliteVectorStoreTests
    {
        [Test]
        public async Task UpsertAsync_ShouldInsertAndUpdateWithoutDuplicates()
        {
            var (dbPath, cs) = TestDbHelper.CreateTempDb();

            try
            {
                await RagDbInitializer.EnsureCreatedAsync(cs);
                var store = new SqliteVectorStore(cs);

                var docId = new DocumentId("doc-1");
                var chunkId = new ChunkId("chunk-1");
                var meta = new ChunkMetadata(pageNumber: 1, startOffset: 0, endOffset: 10);
                var chunkV1 = new TextChunk(chunkId, docId, meta, "Text v1");
                var chunkV2 = new TextChunk(chunkId, docId, meta, "Text v2");

                // Act: insert then update same chunk_id
                await store.UpsertAsync(chunkV1, new float[] { 1f, 0f });
                await store.UpsertAsync(chunkV2, new float[] { 1f, 0f });

                // Assert: only one row exists for chunk_id
                var count = await CountRowsAsync(cs, "chunks", "chunk_id", "chunk-1");
                Assert.That(count, Is.EqualTo(1));
            }
            finally
            {
                TestDbHelper.Cleanup(dbPath);
            }
        }

        [Test]
        public async Task SearchAsync_ShouldReturnTopKByCosineSimilarity()
        {
            var (dbPath, cs) = TestDbHelper.CreateTempDb();

            try
            {
                await RagDbInitializer.EnsureCreatedAsync(cs);
                var store = new SqliteVectorStore(cs);

                var docId = new DocumentId("doc-1");

                // Chunk A embedding aligns with query [1,0]
                var chunkA = new TextChunk(
                    new ChunkId("chunk-A"),
                    docId,
                    new ChunkMetadata(1, 0, 5),
                    "A");

                // Chunk B embedding aligns less with query [1,0]
                var chunkB = new TextChunk(
                    new ChunkId("chunk-B"),
                    docId,
                    new ChunkMetadata(1, 6, 10),
                    "B");

                await store.UpsertAsync(chunkA, new float[] { 1f, 0f });
                await store.UpsertAsync(chunkB, new float[] { 0.2f, 1f });

                // Act
                var results = await store.SearchAsync(new float[] { 1f, 0f }, topK: 1);

                // Assert: top result should be chunk-A
                Assert.That(results.Count, Is.EqualTo(1));
                Assert.That(results[0]?.Chunk?.ChunkId?.Value, Is.EqualTo("chunk-A"));
            }
            finally
            {
                TestDbHelper.Cleanup(dbPath);
            }
        }

        private static async Task<int> CountRowsAsync(string connectionString, string table, string column, string value)
        {
            await using var conn = new Microsoft.Data.Sqlite.SqliteConnection(connectionString);
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM {table} WHERE {column} = $value;";
            cmd.Parameters.AddWithValue("$value", value);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }
}
