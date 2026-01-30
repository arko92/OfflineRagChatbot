using OfflineRag.Application.Models;
using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Application.Interfaces
{
    /// <summary>
    /// Splits page text into smaller chunks that can be embedded and retrieved.
    /// Produces chunks with traceable metadata (page + offsets).
    /// </summary>
    public interface ITextChunker
    {
        /// <summary>
        /// Chunks a single page of text for a given document.
        /// Offsets are 0-based character indices within the page text.
        /// EndOffset should be treated as EXCLUSIVE (recommended).
        /// </summary>
        /// <param name="docId">Document identity.</param>
        /// <param name="pageNumber">1-based page number.</param>
        /// <param name="pageText">Extracted text for the page.</param>
        IEnumerable<TextChunk> Chunk(DocumentId docId, int pageNumber, string pageText);
    }
}
