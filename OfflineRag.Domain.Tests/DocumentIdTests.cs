using OfflineRag.Domain.ValueObjects;

namespace OfflineRag.Domain.Tests
{
    public class DocumentIdTests
    {

        [Test]
        public void Constructor_ShouldThrow_WhenValueIsNullOrWhitespace()
        {
            Assert.Throws<ArgumentException>(() => new DocumentId(""));
            Assert.Throws<ArgumentException>(() => new DocumentId(" "));
        }

        [Test]
        public void Equals_ShouldReturnTrue_ForSameValue()
        {
            var a = new DocumentId("doc1");
            var b = new DocumentId("doc1");

            Assert.That(a.Equals(b), Is.True);
        }
    }
}