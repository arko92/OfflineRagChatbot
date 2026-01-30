using System.Buffers.Binary;

namespace OfflineRag.Infrastructure.VectoreStore
{
    /// <summary>
    /// Converts embedding vectors between float[] and byte[] for SQLite storage.
    /// This is because we are storing the embedding data as BLOBs which 
    /// are essentially in bytes. Thus conversion between floats and bytes needed.
    /// Uses little-endian float32 representation.
    /// </summary>
    public static class EmbeddingSerializer
    {
        /// <summary>
        /// Serializes a float[] embedding into a byte[] (4 bytes per float).
        /// </summary>
        public static byte[] ToBytes(float[] embedding)
        {
            if (embedding is null) throw new ArgumentNullException(nameof(embedding));

            var bytes = new byte[embedding.Length * sizeof(float)];
            for (int i = 0; i < embedding.Length; i++)
            {
                BinaryPrimitives.WriteSingleLittleEndian(bytes.AsSpan(i * 4, 4), embedding[i]);
            }
            return bytes;
        }

        /// <summary>
        /// Deserializes a byte[] into a float[] embedding (4 bytes per float).
        /// </summary>
        public static float[] FromBytes(byte[] bytes)
        {
            if (bytes is null) throw new ArgumentNullException(nameof(bytes));
            if (bytes.Length % 4 != 0) throw new ArgumentException("Invalid embedding blob length.", nameof(bytes));

            var embedding = new float[bytes.Length / 4];
            for (int i = 0; i < embedding.Length; i++)
            {
                embedding[i] = BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(i * 4, 4));
            }
            return embedding;
        }
    }
}
