namespace OfflineRag.Api.Endpoints
{
    /// <summary>
    /// Request payload for asking a question.
    /// </summary>
    public sealed record ChatRequest(string Question);
}
