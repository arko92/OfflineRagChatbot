using OfflineRag.Infrastructure.Embeddings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class OllamaEmbeddingServiceTests
    {
        [Test]
        public async Task EmbedAsync_ShouldReturnVector_WhenOllamaRunning()
        {
            // Skip test if Ollama isn't running locally.
            // (Keeps test suite friendly on machines without Ollama.)
            var http = new HttpClient { BaseAddress = new Uri("http://localhost:11434") };

            var options = new OllamaOptions
            {
                BaseUrl = "http://localhost:11434",
                EmbeddingModel = "nomic-embed-text"
            };

            var svc = new OllamaEmbeddingService(http, options);

            try
            {
                var vec = await svc.EmbedAsync("hello world");
                Assert.That(vec.Length, Is.GreaterThan(10));
            }
            catch (HttpRequestException)
            {
                Assert.Ignore("Ollama is not running on localhost:11434. Start Ollama to run this test.");
            }
        }
    }
}
