using OfflineRag.Application.Models;
using OfflineRag.Application.Services;
using OfflineRag.Domain.ValueObjects;

namespace OfflineRag.Application.Tests
{
    [TestFixture]
    public class PromptBuilderTests
    {
        [Test]
        public void Build_ShouldIncludeSystemInstructions_SourcesAndQuestion()
        {
            // Arrange
            var docId = new DocumentId("doc-1");
            var chunkId = new ChunkId("chunk-1");
            var metadata = new ChunkMetadata(pageNumber: 12, startOffset: 0, endOffset: 10);
            var chunk = new TextChunk(chunkId, docId, metadata, "The normal operating pressure is 160 bar.");

            var results = new List<VectorSearchResult>
        {
            new VectorSearchResult(chunk, score: 0.95)
        };

            var question = "What is the normal operating pressure?";

            // Act
            var prompt = PromptBuilder.Build(question, results);

            // Assert
            Assert.That(prompt, Does.Contain("You are a technical assistant."));
            Assert.That(prompt, Does.Contain("Answer ONLY using the provided sources."));
            Assert.That(prompt, Does.Contain("If the answer is not explicitly present in the sources, reply exactly: Not found"));

            Assert.That(prompt, Does.Contain("Sources:"));
            Assert.That(prompt, Does.Contain("[Page 12] The normal operating pressure is 160 bar."));

            Assert.That(prompt, Does.Contain("Question:"));
            Assert.That(prompt, Does.Contain(question));
        }

        [Test]
        public void Build_ShouldIncludeMultipleSources_InOrderProvided()
        {
            // Arrange
            var docId = new DocumentId("doc-1");

            var chunk1 = new TextChunk(
                new ChunkId("chunk-1"),
                docId,
                new ChunkMetadata(pageNumber: 2, startOffset: 0, endOffset: 5),
                "Chunk one text.");

            var chunk2 = new TextChunk(
                new ChunkId("chunk-2"),
                docId,
                new ChunkMetadata(pageNumber: 5, startOffset: 10, endOffset: 20),
                "Chunk two text.");

            var results = new List<VectorSearchResult>
        {
            new VectorSearchResult(chunk1, 0.90),
            new VectorSearchResult(chunk2, 0.80)
        };

            // Act
            var prompt = PromptBuilder.Build("Any question", results);

            // Assert (order check: chunk1 line appears before chunk2 line)
            var idx1 = prompt.IndexOf("[Page 2] Chunk one text.", StringComparison.Ordinal);
            var idx2 = prompt.IndexOf("[Page 5] Chunk two text.", StringComparison.Ordinal);

            Assert.That(idx1, Is.GreaterThanOrEqualTo(0));
            Assert.That(idx2, Is.GreaterThanOrEqualTo(0));
            Assert.That(idx1, Is.LessThan(idx2));
        }
    }
}