using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Application.Services
{
    /// <summary>
    /// Configuration for document ingestion.
    /// Kept in Application layer so orchestration can be tested deterministically.
    /// </summary>
    public sealed class IngestionOptions
    {
        /// <summary>
        /// Maximum number of chunks to ingest per page to protect against runaway extraction.
        /// Phase 0 safety guard.
        /// </summary>
        public int MaxChunksPerPage { get; init; } = 500;
    }
}
