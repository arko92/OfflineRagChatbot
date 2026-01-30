using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Domain.Tests
{
    [TestFixture]
    public class ChunkMetadataTests
    {
        [Test]
        public void Constructor_ShouldThrow_WhenPageNumberIsLessThan1()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ChunkMetadata(pageNumber: 0, startOffset: 0, endOffset: 10));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenStartOffsetIsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ChunkMetadata(pageNumber: 1, startOffset: -1, endOffset: 10));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEndOffsetIsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ChunkMetadata(pageNumber: 1, startOffset: 0, endOffset: -10));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEndOffsetIsLessThanStartOffset()
        {
            Assert.Throws<ArgumentException>(() =>
                new ChunkMetadata(pageNumber: 1, startOffset: 20, endOffset: 10));
        }

        [Test]
        public void Constructor_ShouldCreate_WhenInputsAreValid()
        {
            var m = new ChunkMetadata(pageNumber: 2, startOffset: 10, endOffset: 25);

            Assert.That(m.PageNumber, Is.EqualTo(2));
            Assert.That(m.StartOffset, Is.EqualTo(10));
            Assert.That(m.EndOffset, Is.EqualTo(25));
        }

        [Test]
        public void Equality_ShouldBeByValue()
        {
            var a = new ChunkMetadata(pageNumber: 3, startOffset: 5, endOffset: 15);
            var b = new ChunkMetadata(pageNumber: 3, startOffset: 5, endOffset: 15);

            Assert.That(a, Is.EqualTo(b));
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }
    }
}
