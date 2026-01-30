
using Microsoft.Data.Sqlite;
using OfflineRag.Infrastructure.Persistence;
using OfflineRag.Infrastructure.Tests.Utilities;

namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class RagDbInitializerTests
    {
        [Test]
        public async Task EnsureCreatedAsync_ShouldCreateChunksTable()
        {
            var (dbPath, cs) = TestDbHelper.CreateTempDb();

            try
            {
                // Act
                await RagDbInitializer.EnsureCreatedAsync(cs);

                // Assert: query sqlite_master for table existence
                await using var conn = new SqliteConnection(cs);
                await conn.OpenAsync();

                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='chunks';";

                var result = await cmd.ExecuteScalarAsync();
                Assert.That(result?.ToString(), Is.EqualTo("chunks"));
            }
            finally
            {
                TestDbHelper.Cleanup(dbPath);
            }
        }
    }
}
