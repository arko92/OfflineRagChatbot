# OfflineRag.Api

## Purpose
Exposes a small **local HTTP API** (Minimal API) to:
- Ingest PDFs
- Ask questions to the offline RAG pipeline

This project wires up Dependency Injection:
- Application services
- Infrastructure implementations
- Config (appsettings.json)
- Logging

The API runs locally (e.g., http://localhost:5000) and is meant for:
- Manual testing (Swagger/OpenAPI UI)
- A future UI client (web/desktop)

## Endpoints (Phase 0)
- POST /ingest  → ingest a PDF from a local file path
- POST /chat    → answer a question using RAG + citations

## NuGet packages (Phase 0) and why we use them

### Swashbuckle.AspNetCore (OpenAPI / Swagger)
**Use case:** Local interactive API docs + test UI.  
This does NOT call OpenAI and does NOT require internet.
It helps us quickly validate:
- Request/response shapes
- Ingestion works
- Chat works

## Notes
- This API is intended to run completely offline.
- Swagger UI is local to your machine and optional for production builds.
