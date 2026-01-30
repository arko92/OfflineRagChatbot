namespace OfflineRag.Api.Endpoints
{
    /// <summary>
    /// Request payload for PDF ingestion.
    /// Path is local file path on the machine running the API.
    /// </summary>
    public sealed record IngestRequest(string PdfPath);
}
