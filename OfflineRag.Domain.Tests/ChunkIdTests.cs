using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Domain.Tests
{
    [TestFixture]
    public class ChunkIdTests
    {
        [Test]
        public void Constructor_ShouldThrow_WhenValueIsNullOrContainWhiteSpaces()
        {
            Assert.Throws<ArgumentException>(() => new ChunkId(""));
            Assert.Throws<ArgumentException>(() => new ChunkId("  "));
        }

        [Test]
        public void Equals_ShouldReturnTrue_WhenValuesAreSame()
        {
            var a = new ChunkId("chunk-xyz");
            var b = new ChunkId("chunk-xyz");

            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void Equals_ShouldReturnFalse_WhenValuesAreDifferent()
        {
            var a = new ChunkId("chunk-a");
            var b = new ChunkId("chunk-b");

            Assert.That(a.Equals(b), Is.False);
        }

        [Test]
        public void ToString_ShouldReturnUnderlyingValue()
        {
            var id = new ChunkId("chunk-123");
            Assert.That(id.ToString(), Is.EqualTo("chunk-123"));
        }


    }
}
