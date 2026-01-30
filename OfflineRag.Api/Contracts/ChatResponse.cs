namespace OfflineRag.Api.Endpoints
{
    /// <summary>
    /// Response payload for a RAG answer, including sources for traceability.
    /// </summary>
    public sealed record ChatResponse(
        string Answer,
        IReadOnlyList<ChatSource> Sources);

    public sealed record ChatSource(
        string ChunkId,
        string DocumentId,
        int PageNumber,
        double Score,
        string Text);
}
