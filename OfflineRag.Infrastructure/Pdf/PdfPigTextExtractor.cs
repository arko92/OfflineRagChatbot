using OfflineRag.Application.Interfaces;
using UglyToad.PdfPig;

namespace OfflineRag.Infrastructure.Pdf
{
    /// <summary>
    /// PdfPig-based implementation of <see cref="IPdfTextExtractor"/>.
    /// Extracts text page-by-page for downstream chunking.
    /// </summary>
    public sealed class PdfPigTextExtractor : IPdfTextExtractor
    {
        public IEnumerable<(int PageNumber, string Text)> Extract(string pdfPath)
        {
            if (string.IsNullOrWhiteSpace(pdfPath))
                throw new ArgumentException("PDF path cannot be null or whitespace.", nameof(pdfPath));

            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF file not found.", nameof(pdfPath));

            var document = PdfDocument.Open(pdfPath);

            // PdfPig uses 1-based page numbering (page.Number)
            foreach (var page in document.GetPages())
            {
                var text = page.Text ?? string.Empty;
                yield return (page.Number, text);
            }
        }
    }
}
