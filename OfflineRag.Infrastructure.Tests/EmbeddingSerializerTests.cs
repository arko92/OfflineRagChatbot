using OfflineRag.Infrastructure.VectoreStore;


namespace OfflineRag.Infrastructure.Tests
{
    [TestFixture]
    public class EmbeddingSerializerTests
    {
        [Test]
        public void ToBytesAndFromBytes_ShouldRoundTrip()
        {
            // Arrange
            var original = new float[] { 0.1f, -2.5f, 3.14159f, 0f };

            // Act
            var bytes = EmbeddingSerializer.ToBytes(original);
            var roundTrip = EmbeddingSerializer.FromBytes(bytes);

            // Assert
            Assert.That(roundTrip.Length, Is.EqualTo(original.Length));
            for (int i = 0; i < original.Length; i++)
            {
                Assert.That(roundTrip[i], Is.EqualTo(original[i]).Within(1e-6));
            }
        }

        [Test]
        public void FromBytes_ShouldThrow_WhenLengthIsInvalid()
        {
            Assert.Throws<ArgumentException>(() => EmbeddingSerializer.FromBytes(new byte[] { 1, 2, 3 }));
        }
    }
}
