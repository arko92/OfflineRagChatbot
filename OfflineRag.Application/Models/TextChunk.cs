using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace OfflineRag.Application.Models
{
    public class TextChunk
    {
        public ChunkId? ChunkId { get; set; }
        public DocumentId? DocumentId { get; set; }
        public ChunkMetadata? ChunkMetadata { get; set; }

        public string ChunkText { get; set; }

        public TextChunk(ChunkId chunkId, DocumentId documentId, ChunkMetadata chunkMetadata, string chunkText)
        {
            if (string.IsNullOrWhiteSpace(chunkText))
            {
                throw new ArgumentException("Chunk text cannot be null, empty, or have any whitespace.", nameof(chunkText));
            }

            ChunkId = chunkId ?? throw new ArgumentNullException(nameof(chunkId));
            DocumentId = documentId ?? throw new ArgumentNullException(nameof(documentId));

            ChunkMetadata = chunkMetadata ?? throw new ArgumentNullException(nameof(chunkMetadata));

            ChunkText = chunkText;
        }
    }
}
