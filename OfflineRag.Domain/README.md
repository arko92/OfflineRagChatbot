# OfflineRag.Domain

## Purpose (Why this project exists)

`OfflineRag.Domain` defines the **core business meaning** of the Offline RAG system,
independent of **how** it is implemented.

It answers questions like:
- What is a *Document*?
- What is a *Chunk*?
- What metadata must always exist for traceability?
- What rules make an answer trustworthy?

This project is the **source of truth** for the system’s concepts and constraints.

---

## What belongs here

Only **pure, technology-agnostic code**:

- Domain models and value objects  
  - `DocumentId`
  - `ChunkId`
  - `ChunkMetadata` (page number, offsets)
- Domain-level exceptions  
  - e.g. `InvalidChunkException`
- Invariants and rules  
  - A chunk **must** have a page number
  - Offsets must be valid
  - IDs must be deterministic

These rules should remain valid even if:
- PDF library changes
- SQLite is replaced
- Ollama is replaced
- API layer is removed

---

## What must NOT go here

❌ No PDF parsing  
❌ No HTTP clients  
❌ No SQLite / database code  
❌ No Ollama / LLM logic  
❌ No JSON / serialization  
❌ No logging frameworks  

If code needs a **NuGet package**, it probably does not belong here.

---

## Why this matters (practically)

- Makes the system **stable under change**
- Prevents infrastructure details from leaking everywhere
- Allows Application & Infrastructure to evolve safely
- Makes testing trivial (no mocks, no IO)

---

## Dependencies (NuGet)

None — by design.

If this project ever needs a NuGet package, the architecture is being violated.
