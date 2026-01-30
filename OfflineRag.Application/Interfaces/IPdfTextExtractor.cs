
namespace OfflineRag.Application.Interfaces
{
    /// <summary>
    /// Extracts text from a PDF in a page-by-page manner.
    /// This is an application "port" implemented by Infrastructure (PdfPig).
    /// </summary>
    public interface IPdfTextExtractor
    {
        /// <summary>
        /// Extracts text from a PDF.
        /// PageNumber is 1-based to match human PDF citations.
        /// </summary>
        /// <param name="pdfPath">Absolute or relative path to a local PDF file.</param>
        /// <returns>Sequence of (PageNumber, Text) tuples.</returns>
        IEnumerable<(int PageNumber, string Text)> Extract(string pdfPath);
    }
}
