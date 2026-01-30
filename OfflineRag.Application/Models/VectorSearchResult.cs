using OfflineRag.Application.Models;

namespace OfflineRag.Application.Models;

/// <summary>
/// Represents a single result returned from a vector similarity search.
/// </summary>
/// <remarks>
/// A <see cref="VectorSearchResult"/> pairs a retrieved <see cref="TextChunk"/>
/// with a similarity score indicating how relevant that chunk is to the query.
/// 
/// This type is part of the Application layer and is intentionally simple:
/// - It does NOT know how similarity is computed
/// - It does NOT perform ranking
/// - It does NOT format output for the user
/// 
/// Its sole responsibility is to carry search results between the
/// vector store and the RAG orchestration logic.
/// </remarks>
public sealed class VectorSearchResult
{
    /// <summary>
    /// The retrieved text chunk that matched the query.
    /// </summary>
    /// <remarks>
    /// This chunk contains:
    /// - The original text
    /// - Document identity
    /// - Provenance metadata (page number, offsets)
    /// 
    /// This information is later used to:
    /// - Build the LLM prompt
    /// - Generate citations
    /// - Debug retrieval quality
    /// </remarks>
    public TextChunk Chunk { get; }

    /// <summary>
    /// Similarity score between the query embedding and the chunk embedding.
    /// </summary>
    /// <remarks>
    /// The meaning of the score is implementation-defined (e.g., cosine similarity),
    /// but the following rule must always hold:
    /// 
    /// Higher score = more similar.
    /// 
    /// The Application layer relies only on relative ordering,
    /// not on absolute score values.
    /// </remarks>
    public double Score { get; }

    /// <summary>
    /// Creates a vector search result.
    /// </summary>
    /// <param name="chunk">
    /// The retrieved text chunk. Must not be null.
    /// </param>
    /// <param name="score">
    /// The similarity score associated with the chunk.
    /// </param>
    public VectorSearchResult(TextChunk chunk, double score)
    {
        Chunk = chunk ?? throw new ArgumentNullException(nameof(chunk));
        Score = score;
    }
}
