using OfflineRag.Domain.ValueObjects;
using OfflineRag.Infrastructure.Chunking;

namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class FixedSizeTextChunkerTests
    {
        [Test]
        public void Constructor_ShouldThrow_WhenOverlapIsGreaterOrEqualToChunkSize()
        {
            Assert.Throws<ArgumentException>(() => new FixedSizeTextChunker(chunkSize: 10, overlap: 10));
            Assert.Throws<ArgumentException>(() => new FixedSizeTextChunker(chunkSize: 10, overlap: 11));
        }

        [Test]
        public void Chunk_ShouldReturnExpectedOffsets_WithExclusiveEndOffset()
        {
            // Arrange
            var docId = new DocumentId("doc-1");
            var pageNumber = 1;
            var pageText = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; // length 26
            var chunker = new FixedSizeTextChunker(chunkSize: 10, overlap: 2); // step=8

            // Act
            var chunks = chunker.Chunk(docId, pageNumber, pageText).ToList();

            // Assert: expected start positions: 0, 8, 16, 24
            // Ends (exclusive): 10, 18, 26, 26
            Assert.That(chunks.Count, Is.EqualTo(4));

            Assert.That(chunks[0]?.ChunkMetadata?.PageNumber, Is.EqualTo(1));
            Assert.That(chunks[0]?.ChunkMetadata?.StartOffset, Is.EqualTo(0));
            Assert.That(chunks[0]?.ChunkMetadata?.EndOffset, Is.EqualTo(10));

            Assert.That(chunks[1]?.ChunkMetadata?.StartOffset, Is.EqualTo(8));
            Assert.That(chunks[1]?.ChunkMetadata?.EndOffset, Is.EqualTo(18));

            Assert.That(chunks[2]?.ChunkMetadata?.StartOffset, Is.EqualTo(16));
            Assert.That(chunks[2]?.ChunkMetadata?.EndOffset, Is.EqualTo(26));

            Assert.That(chunks[3]?.ChunkMetadata?.StartOffset, Is.EqualTo(24));
            Assert.That(chunks[3]?.ChunkMetadata?.EndOffset, Is.EqualTo(26));
        }

        [Test]
        public void Chunk_ShouldSkipWhitespaceOnlyChunks()
        {
            // Arrange
            var docId = new DocumentId("doc-1");
            var chunker = new FixedSizeTextChunker(chunkSize: 5, overlap: 0);

            // pageText contains a whitespace-only region
            var pageText = "AAAAA     BBBBB";

            // Act
            var chunks = chunker.Chunk(docId, 1, pageText).ToList();

            // Assert: should include "AAAAA" and "BBBBB", skip the whitespace chunk
            Assert.That(chunks.Any(c => c.ChunkText == "AAAAA"), Is.True);
            Assert.That(chunks.Any(c => c.ChunkText == "BBBBB"), Is.True);
            Assert.That(chunks.Any(c => string.IsNullOrWhiteSpace(c.ChunkText)), Is.False);
        }
    }

}
