using Microsoft.Extensions.Logging.Abstractions;
using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Models;
using OfflineRag.Application.Services;
using OfflineRag.Domain.ValueObjects;

namespace OfflineRag.Application.Tests
{
    [TestFixture]
    public class RagQueryServiceTests
    {
        [Test]
        public async Task AskAsync_ShouldReturnAnswerAndSources()
        {
            // Arrange
            var embedding = new float[] { 1f, 0f };

            var chunk = new TextChunk(
                new ChunkId("chunk-1"),
                new DocumentId("doc-1"),
                new ChunkMetadata(pageNumber: 12, startOffset: 0, endOffset: 10),
                "The normal operating pressure is 160 bar.");

            var sources = new List<VectorSearchResult>
        {
            new VectorSearchResult(chunk, 0.99)
        };

            var embedder = new FakeEmbedder(embedding);
            var store = new FakeStore(sources);
            var chat = new FakeChat("The normal operating pressure is 160 bar. [Page 12]");
            var logger = NullLogger<RagQueryService>.Instance;

            var svc = new RagQueryService(embedder, store, chat, logger);

            // Act
            var result = await svc.AskAsync("What is the normal operating pressure?", topK: 1);

            // Assert
            Assert.That(result.AnswerText, Does.Contain("160 bar"));
            Assert.That(result.Sources.Count, Is.EqualTo(1));
            Assert.That(chat.LastPrompt, Does.Contain("[Page 12]"));
            Assert.That(embedder.Calls, Is.EqualTo(1));
            Assert.That(store.Calls, Is.EqualTo(1));
        }

        private sealed class FakeEmbedder : IEmbeddingService
        {
            private readonly float[] _vec;
            public int Calls { get; private set; }

            public FakeEmbedder(float[] vec) => _vec = vec;

            public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
            {
                Calls++;
                return Task.FromResult(_vec);
            }
        }

        private sealed class FakeStore : IVectorStore
        {
            private readonly IReadOnlyList<VectorSearchResult> _results;
            public int Calls { get; private set; }

            public FakeStore(IReadOnlyList<VectorSearchResult> results) => _results = results;

            public Task UpsertAsync(TextChunk chunk, float[] embedding, CancellationToken ct = default)
                => Task.CompletedTask;

            public Task<IReadOnlyList<VectorSearchResult>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default)
            {
                Calls++;
                return Task.FromResult(_results);
            }
        }

        private sealed class FakeChat : IChatCompletionService
        {
            private readonly string _answer;
            public string? LastPrompt { get; private set; }

            public FakeChat(string answer) => _answer = answer;

            public Task<string> CompleteAsync(string prompt, CancellationToken ct = default)
            {
                LastPrompt = prompt;
                return Task.FromResult(_answer);
            }
        }
    }
}
