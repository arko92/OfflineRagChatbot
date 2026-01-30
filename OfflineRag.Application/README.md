# OfflineRag.Application

## Purpose
Implements the **use-cases** and orchestration logic (the "brain") of Phase 0:
- Ingest a PDF (extract → chunk → embed → store)
- Answer a question (embed query → retrieve top-k → build prompt → ask local LLM)

This layer depends on **interfaces**, not implementations (SOLID: Dependency Inversion).
Infrastructure details (PDF libraries, SQLite, Ollama HTTP) live in `OfflineRag.Infrastructure`.

## What lives here
- Interfaces (ports): IPdfTextExtractor, ITextChunker, IEmbeddingService, IVectorStore, IChatCompletionService
- Use-case services: PdfIngestionService, RagQueryService
- Application models: Chunk, Document, RagResult

## Dependencies (NuGet)
None required for Phase 0 (keep it focused and testable).
