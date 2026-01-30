using OfflineRag.Infrastructure.Pdf;

namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class PdfPigTextExtractorTests
    {
        [Test]
        public void Extract_ShouldReturnPages_WhenPdfExists()
        {
            // Arrange
            // Put a small test PDF in your test project folder and set:
            // Properties -> Copy to Output Directory -> Copy always
            var pdfPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "sample.pdf");
            var extractor = new PdfPigTextExtractor();

            // Act
            var pages = extractor.Extract(pdfPath).ToList();

            // Assert
            Assert.That(pages.Count, Is.GreaterThan(0));
            Assert.That(pages[0].PageNumber, Is.GreaterThanOrEqualTo(1));
            Assert.That(pages[0].Text, Is.Not.Null);
        }
    }
}