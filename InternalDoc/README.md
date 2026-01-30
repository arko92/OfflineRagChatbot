# OfflineRagChatbot

An **offline, agentic Retrieval-Augmented Generation (RAG) chatbot** built in **C# / .NET 8**. 
The system ingests **PDF documents locally**, builds a **semantic index**, and enables **grounded question-answering** using a **local LLM**—with **zero external network dependency**.

---

## High-Level Goals

* **100% Offline Operation:** No data leaves the local machine.
* **Citation-Grounded:** Every answer must point back to a specific page/source.
* **Technical Focus:** Optimized for technical PDFs (text, tables, figures, and equations).
* **Clean Architecture:** Built using SOLID principles for long-term maintainability.
* **Incremental Evolution:** Phased development from basic RAG to autonomous agents.

---

## Component-Level Folder Architecture



```text
OfflineRagChatbot.sln
│
├── src/
│   ├── OfflineRag.Domain/          # Core business logic & domain entities
│   │   ├── ValueObjects/
│   │   ├── Exceptions/
│   │   └── README.md
│   │
│   ├── OfflineRag.Application/     # Use-cases & orchestration logic
│   │   ├── Interfaces/             # Ports (PDF, embeddings, vector store, LLM)
│   │   ├── Services/               # Ingestion & RAG workflows
│   │   ├── Models/
│   │   └── README.md
│   │
│   ├── OfflineRag.Infrastructure/  # Concrete implementations (Adapters)
│   │   ├── Pdf/                    # PdfPig text extraction
│   │   ├── Chunking/               # Text chunking strategies
│   │   ├── Embeddings/             # Ollama embeddings client
│   │   ├── Llm/                    # Ollama chat client
│   │   ├── VectorStore/            # SQLite + similarity search
│   │   ├── Persistence/
│   │   └── README.md
│   │
│   ├── OfflineRag.Api/             # Local HTTP API (Minimal API)
│   │   ├── Endpoints/
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── README.md
│
└── tests/
    ├── OfflineRag.Application.Tests/
    └── OfflineRag.Infrastructure.Tests/
```


## Phase 0 Workflow (Current Scope)

### PDF Ingestion

1.  **Source:** PDF Document
2.  **Text Extraction:** Utilizes `PdfPig` to pull raw text and coordinates.
3.  **Chunking:** Fixed-size windows with sliding overlap to maintain context.
4.  **Embedding:** Local vector generation via **Ollama**.
5.  **Storage:** Chunks and vectors persisted in a **SQLite Vector Store**.

### Question Answering (RAG)
1.  **User Question:** Received via API.
2.  **Embed Query:** Question is converted to a vector using the same local model.
3.  **Retrieval:** Top-K similarity search performed against SQLite.
4.  **Context Assembly:** Relevant chunks are gathered along with metadata (page numbers).
5.  **Augmentation:** Prompt is constructed for the local LLM (**Ollama**).
6.  **Response:** LLM generates an answer backed by explicit citations.

---

## Technology Stack (Phase 0)

* **.NET 8 / C#**: Primary development framework.
* **ASP.NET Core Minimal API**: Lightweight service hosting.
* **UglyToad.PdfPig**: High-fidelity PDF text extraction.
* **Ollama (Local)**: Hosting for both Embeddings and Chat models.
* **SQLite**: Local database for relational metadata and vector storage.
* **Microsoft.Extensions.Logging**: Standardized system diagnostics.
* **OpenAPI/Swagger**: Interface for local development and testing.

> **Note:** 100% Offline. No cloud services. No external APIs. Fully offline.


## Phased Development Roadmap

### Phase 0 — Text-Only RAG (Current)
* [x] PDF text ingestion
* [x] Chunking + embeddings
* [x] Local vector search
* [x] Grounded answers with page citations

### Phase 1 — Retrieval Quality Improvements
* Hybrid search (BM25 + vectors)
* Cross-encoder reranking
* Context merging logic
* Stronger hallucination guards

### Phase 2 — Tables
* Table extraction from PDFs
* Structured table storage
* Table-aware Q&A (filter, aggregate, compare)

### Phase 3 — Figures & Images
* Figure extraction + caption linking
* Optional local vision model for interpretation
* Figure-aware answers with citations

### Phase 4 — Equations
* Equation extraction (LaTeX / MathML)
* Symbol-aware retrieval
* Equation explanation & lookup

### Phase 5 — Agentic RAG
* **Query Router:** Directs traffic to text, table, figure, or equation tools.
* **Tool Execution:** Autonomous sub-task management.
* **Verification:** Multi-step answer validation and provenance enforcement.

### Phase 6 — Hardening & Governance
* Access control (RBAC)
* Audit logs for all queries
* Encrypted local storage at rest
* Model & data integrity controls

---

## Next Steps (Immediate)

1.  **Project Setup:** Initialize the solution in Visual Studio.
2.  **Core Implementation:**
    * PDF Text Extractor service.
    * Text Chunker logic.
    * SQLite Vector Store schema.
    * Ollama API clients.
3.  **Validation:**
    * Verify full offline functionality.
    * Ensure page-accurate citation mapping.
    * Conduct non-hallucination unit checks.

---

## Design Philosophy

> **Correctness first.**
>
> **Complexity only when justified.**
>
> **Every answer must be traceable to a source.**