using OfflineRag.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OfflineRag.Infrastructure.Embeddings
{
    /// <summary>
    /// Ollama-based implementation of <see cref="IEmbeddingService"/>.
    /// 
    /// Calls a local Ollama server (localhost) to generate embeddings for text.
    /// This remains fully offline as long as Ollama is running locally and the model
    /// is already pulled.
    /// </summary>
    public sealed class OllamaEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _http;
        private readonly OllamaOptions _options;

        public OllamaEmbeddingService(HttpClient httpClient, OllamaOptions options)
        {
            _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <inheritdoc />
        public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text to embed cannot be null/empty.", nameof(text));

            // Ollama embeddings endpoint expects JSON body:
            // { "model": "...", "prompt": "..." }
            var request = new OllamaEmbedRequest
            {
                Model = _options.EmbeddingModel,
                Prompt = text
            };

            using var response = await _http.PostAsJsonAsync(
                requestUri: "/api/embeddings",
                value: request,
                cancellationToken: ct);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                throw new InvalidOperationException(
                    $"Ollama embeddings call failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {body}");
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>(cancellationToken: ct);
            if (result?.Embedding is null || result.Embedding.Length == 0)
                throw new InvalidOperationException("Ollama returned an empty embedding.");

            return result.Embedding;
        }

        /// <summary>
        /// Request contract for Ollama embeddings endpoint.
        /// </summary>
        private sealed class OllamaEmbedRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; init; } = default!;

            // Ollama uses "prompt" for embeddings input text
            [JsonPropertyName("prompt")]
            public string Prompt { get; init; } = default!;
        }

        /// <summary>
        /// Response contract for Ollama embeddings endpoint.
        /// </summary>
        private sealed class OllamaEmbedResponse
        {
            [JsonPropertyName("embedding")]
            public float[] Embedding { get; init; } = [];
        }
    }
}
