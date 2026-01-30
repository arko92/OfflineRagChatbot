namespace OfflineRag.Domain.ValueObjects
{
    /// <summary>
    /// Represents the identity of a single chunk (a piece of text extracted from a document).
    /// </summary>
    public sealed class ChunkId : IEquatable<ChunkId>
    {
        public string Value { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChunkId"/> class with the specified identifier value.
        /// </summary>
        /// <param name="value">The unique identifier value for the document. Cannot be null, empty, or consist only of white-space
        /// characters.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="value"/> is null, empty, or consists only of white-space characters.</exception>

        public ChunkId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Chunk Id cannot be null, empty or have white spaces.", nameof(value));
            }

            Value = value;
        }

        /// <summary>
        /// Determines whether the current <see cref="ChunkId"/> instance is equal to the specified <see
        /// cref="ChunkId"/> value.
        /// </summary>
        /// <param name="other">The <see cref="ChunkId"/> to compare with the current instance.</param>
        /// <returns><see langword="true"/> if the current instance and <paramref name="other"/> represent the same value;
        /// otherwise, <see langword="false"/>.</returns>
        /// <remarks>
        /// This is critical to check HashSet uniqueness and Deduplication during ingestion
        /// </remarks>
        public bool Equals(ChunkId? other)
        {
            return other is not null && Value == other.Value;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current <see cref="ChunkId"/>.
        /// Allows ChunkId to be compared when it’s treated as object.
        /// </summary>
        /// <param name="obj">The object to compare with the current <see cref="ChunkId"/>. This can be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if the specified object is a <see cref="ChunkId"/> and is equal to the current
        /// instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object? obj)
        {
            return Equals(obj as ChunkId);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// Returns the string representation of the current object. For logging and debugging
        /// </summary>
        /// <returns>The value of the object as a string.</returns>
        public override string ToString()
        {
            return Value;
        }

    }
}
