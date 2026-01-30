# OfflineRag.Infrastructure

## Purpose
Contains **concrete implementations** of the interfaces defined in `OfflineRag.Application`:
- PDF text extraction using PdfPig
- Local embeddings + chat completion via Ollama HTTP
- SQLite persistence for chunks + embeddings
- In-process similarity search (cosine) for top-k retrieval

This is the only layer that knows about:
- External libraries (NuGet)
- File system
- HTTP calls to local services (Ollama)
- Database access (SQLite)

## NuGet packages (Phase 0) and why we use them

### 1) UglyToad.PdfPig
**Use case:** Extract text from PDFs offline.  
We use it to read PDFs page-by-page and output `(pageNumber, text)` for chunking.

### 2) Microsoft.Data.Sqlite
**Use case:** Local, file-based database (rag.db).  
We store:
- Document metadata (doc_id, filename, hash)
- Chunk records (chunk_id, page, offsets, text)
- Embeddings as BLOB (float[] serialized)

### 3) Microsoft.Extensions.Http
**Use case:** Proper HttpClient usage via DI (HttpClientFactory).  
We call **Ollama locally** over HTTP (still offline), and this package helps:
- Avoid socket exhaustion
- Centralize timeouts/retries
- Keep clients testable

### 4) System.Text.Json
**Use case:** JSON serialization/deserialization for Ollama requests/responses.  
Used to:
- Send text to Ollama embeddings endpoint
- Send prompts to Ollama chat endpoint
- Parse returned vectors / generated text

## Notes
- This is an offline system: Ollama runs on localhost.
- No external network calls are required.
