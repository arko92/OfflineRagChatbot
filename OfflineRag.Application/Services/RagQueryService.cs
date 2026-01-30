using Microsoft.Extensions.Logging;
using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Application.Services
{
    /// <summary>
    /// Orchestrates the Phase 0 RAG question-answer flow:
    /// Query → Embed → Vector Search → Prompt Build → Chat Completion.
    /// </summary>
    /// <remarks>
    /// This service is pure orchestration and depends only on Application interfaces,
    /// making it easy to unit test with fakes.
    /// </remarks>
    public sealed class RagQueryService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly IChatCompletionService _chatService;
        private readonly ILogger<RagQueryService> _logger;

        public RagQueryService(
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            IChatCompletionService chatService,
            ILogger<RagQueryService> logger)
        {
            _embeddingService = embeddingService ?? throw new ArgumentNullException(nameof(embeddingService));
            _vectorStore = vectorStore ?? throw new ArgumentNullException(nameof(vectorStore));
            _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        }

        /// <summary>
        /// Answers a question using retrieved document chunks as context.
        /// </summary>
        /// <param name="question">User question.</param>
        /// <param name="topK">How many chunks to retrieve for context.</param>
        /// <param name="ct">Cancellation token for cooperative cancellation.</param>
        /// <returns>A <see cref="RagAnswer"/> containing the answer and the sources used.</returns>
        public async Task<RagAnswer> AskAsync(string question, int topK, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(question))
                throw new ArgumentException("Question cannot be null/empty.", nameof(question));

            if (topK <= 0)
                throw new ArgumentOutOfRangeException(nameof(topK), "topK must be > 0.");

            long embedMs, searchMs, promptMs, chatMs;

            var totalSw = Stopwatch.StartNew();

            // 1) Embed the query
            var sw = Stopwatch.StartNew();
            var queryEmbedding = await _embeddingService.EmbedAsync(question, ct);
            sw.Stop();
            embedMs = sw.ElapsedMilliseconds;


            // 2) Retrieve relevant chunks
            sw.Restart();
            var sources = await _vectorStore.SearchAsync(queryEmbedding, topK, ct);
            sw.Stop();
            searchMs = sw.ElapsedMilliseconds;


            // 3) Build prompt (Phase 0 deterministic prompt)
            sw.Restart();
            var prompt = PromptBuilder.Build(question, sources);
            sw.Stop();
            promptMs = sw.ElapsedMilliseconds;

            // 4) Ask local chat model
            sw.Restart();
            var raw = await _chatService.CompleteAsync(prompt, ct);

            // Parse and normalize
            var (cleanAnswer, pages) = RagOutputParser.Parse(raw);
            sw.Stop();
            chatMs = sw.ElapsedMilliseconds;

            totalSw.Stop();

            // 🔹 Single aggregated timing log
            _logger.LogInformation(
                """
                RAG TIMING SUMMARY
                  EmbedQuery     : {EmbedMs} ms
                  VectorSearch   : {SearchMs} ms
                  PromptBuild    : {PromptMs} ms
                  ChatCompletion : {ChatMs} ms
                  TOTAL          : {TotalMs} ms
                """,
                embedMs,
                searchMs,
                promptMs,
                chatMs,
                totalSw.ElapsedMilliseconds);

            return new RagAnswer(cleanAnswer, sources);
        }
    }
}
