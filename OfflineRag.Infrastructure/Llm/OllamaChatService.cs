using OfflineRag.Application.Interfaces;
using OfflineRag.Infrastructure.Embeddings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OfflineRag.Infrastructure.Llm
{
    /// <summary>
    /// Ollama-based implementation of <see cref="IChatCompletionService"/>.
    /// 
    /// Sends a prompt to a locally running Ollama server and returns the generated response.
    /// This remains fully offline as long as Ollama is running on localhost and the model
    /// has already been downloaded (pulled).
    /// </summary>
    public sealed class OllamaChatService : IChatCompletionService
    {
        private readonly HttpClient _http;
        private readonly OllamaOptions _options;

        public OllamaChatService(HttpClient httpClient, OllamaOptions options)
        {
            _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <inheritdoc />
        public async Task<string> CompleteAsync(string prompt, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be null/empty.", nameof(prompt));

            // Phase 0 approach:
            // - Use a single user message containing our fully constructed prompt.
            // - Keep temperature low for grounded responses.
            var request = new OllamaChatRequest
            {
                Model = _options.ChatModel,
                Stream = false,
                Options = new OllamaChatOptions
                {
                    Temperature = _options.Temperature,
                    NumPredict = _options.NumPredict
                },
                Messages = new[]
                {
                new OllamaMessage
                {
                    Role = "user",
                    Content = prompt
                }
            }
            };

            using var response = await _http.PostAsJsonAsync(
                requestUri: "/api/chat",
                value: request,
                cancellationToken: ct);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                throw new InvalidOperationException(
                    $"Ollama chat call failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {body}");
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: ct);
            var content = result?.Message?.Content;

            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException("Ollama returned an empty chat response.");

            return content.Trim();
        }

        /// <summary>
        /// Request contract for Ollama /api/chat.
        /// We set Stream=false to receive a single JSON response.
        /// </summary>
        private sealed class OllamaChatRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; init; } = default!;

            [JsonPropertyName("stream")]
            public bool Stream { get; init; }

            [JsonPropertyName("options")]
            public OllamaChatOptions? Options { get; init; }

            [JsonPropertyName("messages")]
            public OllamaMessage[] Messages { get; init; } = Array.Empty<OllamaMessage>();
        }

        /// <summary>
        /// Minimal subset of Ollama chat options needed for Phase 0.
        /// </summary>
        private sealed class OllamaChatOptions
        {
            [JsonPropertyName("temperature")]
            public double Temperature { get; init; }

            // Ollama uses num_predict to limit output length
            [JsonPropertyName("num_predict")]
            public int? NumPredict { get; init; }
        }

        /// <summary>
        /// Chat message structure for Ollama.
        /// </summary>
        private sealed class OllamaMessage
        {
            [JsonPropertyName("role")]
            public string Role { get; init; } = default!;

            [JsonPropertyName("content")]
            public string Content { get; init; } = default!;
        }

        /// <summary>
        /// Response contract for Ollama /api/chat when stream=false.
        /// </summary>
        private sealed class OllamaChatResponse
        {
            [JsonPropertyName("message")]
            public OllamaMessage? Message { get; init; }
        }
    }
}
