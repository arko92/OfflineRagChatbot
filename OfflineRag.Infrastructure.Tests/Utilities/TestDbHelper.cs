
namespace OfflineRag.Infrastructure.Tests.Utilities
{
    internal static class TestDbHelper
    {
        public static (string DbPath, string ConnectionString) CreateTempDb()
        {
            var dbPath = Path.Combine(Path.GetTempPath(), $"ragtest_{Guid.NewGuid():N}.db");
            var connString = $"Data Source={dbPath}";
            return (dbPath, connString);
        }

        public static void Cleanup(string dbPath)
        {
            try
            {
                if (File.Exists(dbPath))
                    File.Delete(dbPath);
            }
            catch
            {
                // best-effort cleanup

            }
        }
    }
}
