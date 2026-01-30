using OfflineRag.Application.Models;

namespace OfflineRag.Application.Interfaces
{
    /// <summary>
    /// Provides storage and similarity search capabilities for embedded text chunks.
    /// 
    /// This abstraction represents a vector database from the Application layer’s
    /// point of view. It hides all storage and search implementation details
    /// (SQLite, in-memory, external vector DB, etc.).
    /// </summary>
    /// <remarks>
    /// The vector store is a critical part of the RAG pipeline:
    /// - It stores embeddings generated from document chunks
    /// - It retrieves the most relevant chunks for a query embedding
    /// 
    /// All operations are asynchronous to avoid blocking threads during
    /// disk IO or computation-heavy similarity search.
    /// </remarks>
    public interface IVectorStore
    {
        /// <summary>
        /// Inserts or updates a text chunk and its embedding into the vector store.
        /// </summary>
        /// <param name="chunk">
        /// The text chunk along with its identity and metadata.
        /// The chunk must already be validated by the Application layer.
        /// </param>
        /// <param name="embedding">
        /// The embedding vector corresponding to the chunk text.
        /// Implementations should assume this vector is already normalized
        /// (or document whether normalization is handled internally).
        /// </param>
        /// <param name="ct">
        /// A <see cref="CancellationToken"/> used to cooperatively cancel the operation.
        /// 
        /// This is important for:
        /// - Aborting long PDF ingestion
        /// - Graceful application shutdown
        /// - Preventing unnecessary work after request cancellation
        /// </param>
        /// <returns>
        /// A task representing the asynchronous upsert operation.
        /// </returns>
        /// <remarks>
        /// Implementations should ensure idempotency:
        /// inserting the same <see cref="TextChunk"/> (same ChunkId) multiple times
        /// must not create duplicates.
        /// </remarks>
        Task UpsertAsync(
            TextChunk chunk,
            float[] embedding,
            CancellationToken ct = default);

        /// <summary>
        /// Searches for the most similar text chunks to the given query embedding.
        /// </summary>
        /// <param name="queryEmbedding">
        /// The embedding vector representing the user query.
        /// </param>
        /// <param name="topK">
        /// The maximum number of results to return.
        /// </param>
        /// <param name="ct">
        /// A <see cref="CancellationToken"/> used to cancel the search operation.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous search operation.
        /// When awaited, it yields a read-only list of
        /// <see cref="VectorSearchResult"/> ordered by similarity score
        /// (highest similarity first).
        /// </returns>
        /// <remarks>
        /// The similarity score is implementation-defined, but higher values
        /// must always indicate greater similarity.
        /// 
        /// The returned results are later used to:
        /// - Build the RAG context
        /// - Provide citations (page numbers, chunk metadata)
        /// </remarks>
        Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
            float[] queryEmbedding,
            int topK,
            CancellationToken ct = default);

    }
}
