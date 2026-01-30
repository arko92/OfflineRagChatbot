using OfflineRag.Application.Interfaces;
using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Application.Services
{
    /// <summary>
    /// Orchestrates PDF ingestion into the vector store:
    /// PDF → Extract text → Chunk → Embed → Store.
    /// </summary>
    /// <remarks>
    /// This service depends only on Application interfaces (ports),
    /// so it is testable without PDF libraries, databases, or LLMs.
    /// </remarks>
    public sealed class PdfIngestionService
    {
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly ITextChunker _chunker;
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly IngestionOptions _options;

        public PdfIngestionService(
            IPdfTextExtractor pdfTextExtractor,
            ITextChunker chunker,
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            IngestionOptions options)
        {
            _pdfTextExtractor = pdfTextExtractor ?? throw new ArgumentNullException(nameof(pdfTextExtractor));
            _chunker = chunker ?? throw new ArgumentNullException(nameof(chunker));
            _embeddingService = embeddingService ?? throw new ArgumentNullException(nameof(embeddingService));
            _vectorStore = vectorStore ?? throw new ArgumentNullException(nameof(vectorStore));
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        /// Ingests a local PDF into the vector store.
        /// </summary>
        /// <param name="pdfPath">Path to the local PDF file.</param>
        /// <param name="documentId">
        /// Deterministic identifier for the document (e.g., hash of file).
        /// Phase 0 keeps ID generation outside the Domain layer.
        /// </param>
        /// <param name="ct">Cancellation token for cooperative cancellation.</param>
        public async Task IngestAsync(string pdfPath, DocumentId documentId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(pdfPath))
                throw new ArgumentException("PDF path cannot be null/empty.", nameof(pdfPath));

            if (documentId is null)
                throw new ArgumentNullException(nameof(documentId));

            // Extract page text
            foreach (var (pageNumber, pageText) in _pdfTextExtractor.Extract(pdfPath))
            {
                ct.ThrowIfCancellationRequested();

                // Chunk page
                var chunks = _chunker.Chunk(documentId, pageNumber, pageText);

                int count = 0;
                foreach (var chunk in chunks)
                {
                    ct.ThrowIfCancellationRequested();

                    count++;
                    if (count > _options.MaxChunksPerPage)
                        throw new InvalidOperationException(
                            $"Exceeded MaxChunksPerPage ({_options.MaxChunksPerPage}) on page {pageNumber}. " +
                            "Check PDF extraction/chunking configuration.");

                    // Embed and store
                    var embedding = await _embeddingService.EmbedAsync(chunk.ChunkText, ct);
                    await _vectorStore.UpsertAsync(chunk, embedding, ct);
                }
            }
        }
    }
}
