namespace OfflineRag.Domain.ValueObjects
{
    /// <summary>
    /// ChunkMetadata captures the exact location of a chunk inside the original 
    /// PDF so every retrieved chunk (and every answer) is traceable.
    /// It enables
    /// 1. Citations: e.g. “Answer sourced from page 12”
    /// 2. Debugging retrieval: you can inspect which exact portion of a page was embedded
    /// 3. Determinism: stable identification when re-ingesting
    /// </summary>
    /// <param name="PageNumber">
    /// 1-based page number in the source PDF.
    /// (We use 1-based indexing because that's how humans cite PDF pages.)
    /// </param>
    /// <param name="StartOffset">
    /// 0-based character offset within the extracted page text where the chunk begins.
    /// </param>
    /// <param name="EndOffset">
    /// 0-based character offset within the extracted page text where the chunk ends (inclusive or exclusive—
    /// pick one convention and keep it consistent across the system).
    /// Phase 0 recommendation: treat EndOffset as EXCLUSIVE (like string slicing).
    /// </param>
    public sealed record ChunkMetadata
    {
        /// <summary>1-based page number in the source PDF.</summary>
        public int PageNumber { get; init; }

        /// <summary>0-based character offset where the chunk starts within the page text.</summary>
        public int StartOffset { get; init; }

        /// <summary>
        /// 0-based character offset where the chunk ends within the page text.
        /// Phase 0 convention: EndOffset is EXCLUSIVE.
        /// </summary>
        public int EndOffset { get; init; }


        /// <summary>
        /// Creates validated chunk metadata.
        /// Throws if any invariant is violated.
        /// </summary>
        public ChunkMetadata(int pageNumber, int startOffset, int endOffset)
        {
            if (pageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), pageNumber,
                    "PageNumber must be >= 1 (1-based page indexing).");

            if (startOffset < 0)
                throw new ArgumentOutOfRangeException(nameof(startOffset), startOffset,
                    "StartOffset must be >= 0.");

            if (endOffset < 0)
                throw new ArgumentOutOfRangeException(nameof(endOffset), endOffset,
                    "EndOffset must be >= 0.");

            if (endOffset < startOffset)
                throw new ArgumentException("EndOffset must be >= StartOffset.", nameof(endOffset));

            PageNumber = pageNumber;
            StartOffset = startOffset;
            EndOffset = endOffset;
        }
    }
}
