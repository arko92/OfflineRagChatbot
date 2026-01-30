namespace OfflineRag.Domain.ValueObjects
{
    /// <summary>
    /// Represents the identity of a PDF document.
    /// Defines a DocumentID and its rules.
    /// </summary>
    public sealed class DocumentId : IEquatable<DocumentId>
    {
        public string Value { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentId"/> class with the specified identifier value.
        /// </summary>
        /// <param name="value">The unique identifier value for the document. Cannot be null, empty, or consist only of white-space
        /// characters.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="value"/> is null, empty, or consists only of white-space characters.</exception>
        public DocumentId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "DocumentId cannot be null, empty, or whitespace.", nameof(value));
            }

            Value = value;
        }

        /// <summary>
        /// Determines whether the current <see cref="DocumentId"/> instance is equal to the specified <see
        /// cref="DocumentId"/> value.
        /// </summary>
        /// <param name="other">The <see cref="DocumentId"/> to compare with the current instance.</param>
        /// <returns><see langword="true"/> if the current instance and <paramref name="other"/> represent the same value;
        /// otherwise, <see langword="false"/>.</returns>
        /// <remarks>
        /// This is critical to check HashSet uniqueness and Deduplication during ingestion
        /// </remarks>
        public bool Equals(DocumentId? other)
        {
            return other is not null && Value == other.Value;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current <see cref="DocumentId"/>.
        /// Allows DocumentId to be compared when it’s treated as object.
        /// </summary>
        /// <param name="obj">The object to compare with the current <see cref="DocumentId"/>. This can be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if the specified object is a <see cref="DocumentId"/> and is equal to the current
        /// instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object? obj)
        {
            return Equals(obj as DocumentId);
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
