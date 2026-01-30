using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Infrastructure.Embeddings
{
    /// <summary>
    /// Configuration for connecting to a local Ollama server.
    /// Ollama must be running on the same machine (offline).
    /// </summary>
    public sealed class OllamaOptions
    {
        /// <summary>
        /// Base URL of the local Ollama server (e.g., http://localhost:11434).
        /// </summary>
        public string BaseUrl { get; init; } = "http://localhost:11434";

        /// <summary>
        /// Name of the embedding model installed in Ollama (e.g., "nomic-embed-text").
        /// </summary>
        public string EmbeddingModel { get; init; } = "nomic-embed-text";

        /// <summary>
        /// Name of the chat/instruct model installed in Ollama (e.g., "llama3.1:8b").
        /// </summary>
        public string ChatModel { get; init; } = "llama3.1:8b";

        /// <summary>
        /// Temperature controls creativity. Phase 0: keep low for factual, grounded answers.
        /// </summary>
        public double Temperature { get; init; } = 0.1;

        /// <summary>
        /// Optional cap on generated tokens. Helps avoid overly long answers in Phase 0.
        /// </summary>
        public int? NumPredict { get; init; } = 300;
    }
}
