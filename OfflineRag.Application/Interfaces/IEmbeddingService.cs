namespace OfflineRag.Application.Interfaces
{
    /// <summary>
    /// Produces vector embeddings for chunkText using an offline embedding model.
    /// 
    /// The operation is asynchronous because embedding generation typically involves
    /// IO-bound work (e.g., HTTP calls to a local model server such as Ollama) and
    /// should not block the calling thread.
    /// </summary>
    public interface IEmbeddingService
    {
        /// <summary>
        /// Converts the provided chunkText into a numeric embedding vector.
        /// </summary>
        /// <param name="chunkText">
        /// The input chunkText to be embedded. This is typically a document chunk or a user query.
        /// </param>
        /// <param name="ct">
        /// A <see cref="CancellationToken"/> that can be used to cancel the operation.
        /// 
        /// Cancellation is important in scenarios such as:
        /// - HTTP request aborts (client disconnects)
        /// - API timeouts
        /// - Application shutdown during long-running ingestion
        /// 
        /// Implementations should periodically observe this token and stop work
        /// cooperatively if cancellation is requested.
        /// </param>
        /// <returns>
        /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
        /// When awaited, the task yields a <c>float[]</c> embedding vector.
        /// </returns>
        /// <remarks>
        /// This method is asynchronous to avoid blocking threads while waiting for
        /// embedding computation or model responses.
        /// 
        /// The returned task should be awaited by callers:
        /// <code>
        /// float[] embedding = await embeddingService.EmbedAsync(chunkText, ct);
        /// </code>
        /// </remarks>
        Task<float[]> EmbedAsync(string chunkText, CancellationToken ct = default);
    }
}
