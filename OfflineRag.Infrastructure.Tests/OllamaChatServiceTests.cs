using OfflineRag.Infrastructure.Embeddings;
using OfflineRag.Infrastructure.Llm;


namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class OllamaChatServiceTests
    {
        [Test]
        public async Task CompleteAsync_ShouldReturnText_WhenOllamaRunning()
        {
            var http = new HttpClient { BaseAddress = new Uri("http://localhost:11434") };

            var options = new OllamaOptions
            {
                BaseUrl = "http://localhost:11434",
                ChatModel = "llama3.1:8b",
                Temperature = 0.1,
                NumPredict = 100
            };

            var svc = new OllamaChatService(http, options);

            try
            {
                var response = await svc.CompleteAsync("Reply with exactly: OK");
                Assert.That(response, Does.Contain("OK"));
            }
            catch (HttpRequestException)
            {
                Assert.Ignore("Ollama is not running on localhost:11434. Start Ollama to run this test.");
            }
        }
    }
}
