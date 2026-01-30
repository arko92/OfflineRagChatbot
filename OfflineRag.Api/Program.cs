
using OfflineRag.Api.Endpoints;
using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Services;
using OfflineRag.Infrastructure.Chunking;
using OfflineRag.Infrastructure.Embeddings;
using OfflineRag.Infrastructure.Llm;
using OfflineRag.Infrastructure.Pdf;
using OfflineRag.Infrastructure.Persistence;
using OfflineRag.Infrastructure.VectoreStore;

namespace OfflineRag.Api
{


    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            /// <summary>
            /// Bind configuration into strongly typed settings for Phase 0.
            /// </summary>
            var ragSection = builder.Configuration.GetSection("Rag");
            var ollamaSection = builder.Configuration.GetSection("Ollama");
            var storageSection = builder.Configuration.GetSection("Storage");

            // Read config values (simple Phase 0 approach)
            int chunkSize = ragSection.GetValue<int>("ChunkSize");
            int chunkOverlap = ragSection.GetValue<int>("ChunkOverlap");
            int topK = ragSection.GetValue<int>("TopK");
            int maxChunksPerPage = ragSection.GetValue<int>("MaxChunksPerPage");

            var sqlitePath = storageSection.GetValue<string>("SqlitePath") ?? "rag.db";
            var sqliteConnectionString = $"Data Source={sqlitePath}";

            // Ollama options for both embedding and chat services
            var ollamaOptions = new OllamaOptions
            {
                BaseUrl = ollamaSection.GetValue<string>("BaseUrl") ?? "http://localhost:11434",
                EmbeddingModel = ollamaSection.GetValue<string>("EmbeddingModel") ?? "nomic-embed-text",
                ChatModel = ollamaSection.GetValue<string>("ChatModel") ?? "llama3.1:8b",
                Temperature = ollamaSection.GetValue<double>("Temperature"),
                NumPredict = ollamaSection.GetValue<int?>("NumPredict")
            };

            /// <summary>
            /// Register Application services (use-cases).
            /// </summary>
            builder.Services.AddSingleton(new IngestionOptions { MaxChunksPerPage = maxChunksPerPage });
            builder.Services.AddScoped<PdfIngestionService>();
            builder.Services.AddScoped<RagQueryService>();

            /// <summary>
            /// Register Infrastructure implementations (ports).
            /// These satisfy Application interfaces.
            /// </summary>
            builder.Services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();
            builder.Services.AddSingleton<ITextChunker>(_ => new FixedSizeTextChunker(chunkSize, chunkOverlap));
            builder.Services.AddSingleton<IVectorStore>(_ => new SqliteVectorStore(sqliteConnectionString));

            /// <summary>
            /// Register HttpClients for local Ollama.
            /// Using HttpClientFactory avoids socket exhaustion and centralizes base URL.
            /// </summary>
            builder.Services.AddSingleton(ollamaOptions);

            builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client =>
            {
                client.BaseAddress = new Uri(ollamaOptions.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(60);
            });

            builder.Services.AddHttpClient<IChatCompletionService, OllamaChatService>(client =>
            {
                client.BaseAddress = new Uri(ollamaOptions.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(120);
            });

            var app = builder.Build();

            /// <summary>
            /// Ensure SQLite schema exists on startup.
            /// Phase 0 uses a single local DB file.
            /// </summary>
            await RagDbInitializer.EnsureCreatedAsync(sqliteConnectionString);

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            /// <summary>
            /// Health endpoint for quick offline verification.
            /// </summary>
            app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

            /// <summary>
            /// Ingest endpoint: reads PDF from local disk, chunks it, embeds each chunk,
            /// and stores in SQLite.
            /// </summary>
            app.MapPost("/ingest", async (
                IngestRequest request,
                PdfIngestionService ingestionService,
                ILoggerFactory loggerFactory,
                CancellationToken ct) =>
            {
                var logger = loggerFactory.CreateLogger("Ingest");

                if (string.IsNullOrWhiteSpace(request.PdfPath))
                    return Results.BadRequest("PdfPath is required.");

                // Phase 0: Use a deterministic document id based on path + last write time.
                // (Later: replace with file hash.)
                var lastWrite = File.GetLastWriteTimeUtc(request.PdfPath).Ticks;
                var docIdValue = $"{Path.GetFileName(request.PdfPath)}:{lastWrite}";
                var docId = new OfflineRag.Domain.ValueObjects.DocumentId(docIdValue);

                logger.LogInformation("Ingest started. PdfPath={PdfPath}, DocId={DocId}", request.PdfPath, docIdValue);

                await ingestionService.IngestAsync(request.PdfPath, docId, ct);

                logger.LogInformation("Ingest completed. PdfPath={PdfPath}, DocId={DocId}", request.PdfPath, docIdValue);

                return Results.Ok(new { message = "Ingested", documentId = docIdValue });
            })
            .WithName("IngestPdf");


            /// <summary>
            /// Chat endpoint: embeds the question, retrieves top-k chunks, builds prompt,
            /// asks local LLM, and returns answer with sources.
            /// </summary>
            _ = app.MapPost("/chat", async (
                ChatRequest request,
                RagQueryService ragService,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.Question))
                    return Results.BadRequest("Question is required.");

                var result = await ragService.AskAsync(request.Question, topK, ct);

                var response = new ChatResponse(
                    Answer: result.AnswerText,
                    Sources: result.Sources.Select(s => new ChatSource(
                        ChunkId: s.Chunk.ChunkId.Value,
                        DocumentId: s.Chunk.DocumentId.Value,
                        PageNumber: s.Chunk.ChunkMetadata.PageNumber,
                        Score: s.Score,
                        Text: s.Chunk.ChunkText
                    )).ToList()
                );

                return Results.Ok(response);
            })
            .WithName("Chat");



            app.Run();
        }
    }
}
