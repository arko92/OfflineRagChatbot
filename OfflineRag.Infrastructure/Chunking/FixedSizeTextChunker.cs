using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Models;
using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OfflineRag.Infrastructure.Chunking
{
    /// <summary>
    /// Splits a single page of text into fixed-size overlapping chunks.
    /// Offsets are 0-based character indices within the page text.
    /// EndOffset is EXCLUSIVE (recommended .NET slicing convention).
    /// </summary>
    public sealed class FixedSizeTextChunker : ITextChunker
    {
        private readonly int _chunkSize;
        private readonly int _overlap;
        private readonly int _step;

        /// <param name="chunkSize">Number of characters per chunk (before trimming).</param>
        /// <param name="overlap">Number of characters that overlap between consecutive chunks.</param>
        public FixedSizeTextChunker(int chunkSize, int overlap)
        {
            if (chunkSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(chunkSize), "ChunkSize must be > 0.");

            if (overlap < 0)
                throw new ArgumentOutOfRangeException(nameof(overlap), "Overlap must be >= 0.");

            if (overlap >= chunkSize)
                throw new ArgumentException("Overlap must be smaller than ChunkSize to avoid infinite loops.", nameof(overlap));

            _chunkSize = chunkSize;
            _overlap = overlap;
            _step = _chunkSize - _overlap;
        }

        public IEnumerable<TextChunk> Chunk(DocumentId docId, int pageNumber, string pageText)
        {
            if (docId is null) throw new ArgumentNullException(nameof(docId));
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber), "PageNumber must be >= 1.");
            if (string.IsNullOrEmpty(pageText)) yield break;

            int start = 0;
            int length = pageText.Length;

            while (start < length)
            {
                int end = Math.Min(start + _chunkSize, length); // EXCLUSIVE

                // Extract raw substring for traceability. (Keep exact offsets.)
                var raw = pageText.Substring(start, end - start);

                // If the raw chunk is only whitespace, skip it (but still advance).
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    var chunkIdValue = $"{docId.Value}:p{pageNumber}:{start}-{end}";
                    var chunkId = new ChunkId(chunkIdValue);

                    var chunkMetadata = new ChunkMetadata(
                        pageNumber: pageNumber,
                        startOffset: start,
                        endOffset: end);

                    // Keep text trimmed for better embedding quality, but offsets refer to raw pageText.
                    var chunkText = raw.Trim();

                    yield return new TextChunk(chunkId, docId, chunkMetadata, chunkText);
                }

                // Move forward by step
                start += _step;
            }
        }
    }
}
