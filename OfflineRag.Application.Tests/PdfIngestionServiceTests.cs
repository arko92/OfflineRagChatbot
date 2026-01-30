using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Models;
using OfflineRag.Application.Services;
using OfflineRag.Domain.ValueObjects;

namespace OfflineRag.Application.Tests
{
    [TestFixture]
    public class PdfIngestionServiceTests
    {
        [Test]
        public async Task IngestAsync_ShouldEmbedAndUpsertAllChunks()
        {
            // Arrange
            var extractor = new FakePdfTextExtractor(new[]
            {
            (PageNumber: 1, Text: "Hello world"),
            (PageNumber: 2, Text: "Second page text")
        });

            var chunker = new FakeChunker();
            var embedder = new FakeEmbedder();
            var store = new FakeVectorStore();

            var svc = new PdfIngestionService(
                extractor,
                chunker,
                embedder,
                store,
                new IngestionOptions { MaxChunksPerPage = 10 });

            // Act
            await svc.IngestAsync("dummy.pdf", new DocumentId("doc-1"));

            // Assert: FakeChunker yields 1 chunk per page => 2 chunks total
            Assert.That(embedder.Calls, Is.EqualTo(2));
            Assert.That(store.Upserts, Is.EqualTo(2));
        }

        private sealed class FakePdfTextExtractor : IPdfTextExtractor
        {
            private readonly IEnumerable<(int PageNumber, string Text)> _pages;
            public FakePdfTextExtractor(IEnumerable<(int PageNumber, string Text)> pages) => _pages = pages;
            public IEnumerable<(int PageNumber, string Text)> Extract(string pdfPath) => _pages;
        }

        private sealed class FakeChunker : ITextChunker
        {
            public IEnumerable<TextChunk> Chunk(DocumentId docId, int pageNumber, string pageText)
            {
                // One chunk per page for test simplicity.
                yield return new TextChunk(
                    new ChunkId($"{docId.Value}:p{pageNumber}:0-{pageText.Length}"),
                    docId,
                    new ChunkMetadata(pageNumber, 0, pageText.Length),
                    pageText);
            }
        }

        private sealed class FakeEmbedder : IEmbeddingService
        {
            public int Calls { get; private set; }
            public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
            {
                Calls++;
                return Task.FromResult(new float[] { 1f, 0f, 0f });
            }
        }

        private sealed class FakeVectorStore : IVectorStore
        {
            public int Upserts { get; private set; }

            public Task UpsertAsync(TextChunk chunk, float[] embedding, CancellationToken ct = default)
            {
                Upserts++;
                return Task.CompletedTask;
            }

            public Task<IReadOnlyList<VectorSearchResult>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default)
                => Task.FromResult<IReadOnlyList<VectorSearchResult>>(Array.Empty<VectorSearchResult>());
        }
    }
}
