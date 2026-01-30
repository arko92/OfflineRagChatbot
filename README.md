# Offline Agentic RAG Chatbot

A **fully offline**, **agentic Retrieval-Augmented Generation (RAG)** chatbot built in **C# (.NET 8)**.  
The system ingests **PDF documents** and enables **fast, grounded question-answering** using a local LLM — no cloud APIs, no OpenAI, no internet required after setup.

The project is designed incrementally, starting with a **Phase-0 MVP** that prioritizes correctness, observability, and clean architecture.

---

## Features (Phase 0)

- Fully offline execution  
- PDF ingestion (text-only)  
- Deterministic chunking with metadata (page + offsets)  
- Local embeddings via Ollama  
- Local chat model via Ollama  
- SQLite-based vector storage (no external DB)  
- Clean Architecture (Domain / Application / Infrastructure / API)  
- Unit-tested domain and application logic  
- Aggregated timing logs for performance analysis  
- Grounded answers with explicit source pages  

---

## Architecture Overview

PDF  
↓  
Text Extraction (PdfPig)  
↓  
Chunking (Fixed size + overlap)  
↓  
Embedding (Ollama – nomic-embed-text)  
↓  
Vector Store (SQLite + cosine similarity)  
↓  
Retrieval (top-k)  
↓  
Prompt Builder (strict, grounded)  
↓  
Chat Completion (Ollama – llama3.1:8b)

---

## Solution Structure

OfflineRagChatbot/
├── OfflineRag.Domain  
├── OfflineRag.Application  
├── OfflineRag.Infrastructure  
├── OfflineRag.Api  
└── Tests  

---

## Models Used (Offline)

### Embeddings
- Model: nomic-embed-text  
- Reason: Lightweight, strong retrieval quality, widely used for RAG

### Chat Model
- Model: llama3.1:8b  
- Reason: Good instruction-following, stable local inference

---

## Setup Instructions

1. Install Ollama  
   https://ollama.com

2. Pull required models (one-time)

   ollama pull nomic-embed-text  
   ollama pull llama3.1:8b

3. Start Ollama

   ollama serve

4. Run the API

- Open the solution in Visual Studio 2022  
- Set OfflineRag.Api as Startup Project  
- Press F5  

Swagger UI will be available at:  
http://localhost:{port}/swagger

---

## API Usage

### Ingest a PDF

POST /ingest

{
  "pdfPath": "C:\\path\\to\\document.pdf"
}

### Ask a Question

POST /chat

{
  "question": "What is the normal operating pressure?"
}

---

## Observability

Each /chat request logs a single aggregated timing summary:
- Query embedding
- Vector search
- Prompt building
- Chat completion
- Total request time

---

## Roadmap

Phase 1:
- Table extraction from PDFs
- Structured citations
- In-memory vector cache

Phase 2:
- ANN indexing
- Multi-document querying
- Streaming responses

Phase 3:
- Hybrid retrieval
- Tool-using agents
- Access control

---

## License

MIT
