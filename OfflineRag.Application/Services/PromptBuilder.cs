using System.Text;
using OfflineRag.Application.Models;

namespace OfflineRag.Application.Services;

/// <summary>
/// Builds prompts for the chat model using retrieved context.
/// 
/// This class is intentionally simple and deterministic in Phase 0.
/// Its primary goal is to ensure answers are grounded in provided sources.
/// </summary>
public static class PromptBuilder
{
    /// <summary>
    /// Builds a prompt instructing the model to answer a question
    /// using only the provided search results.
    /// </summary>
    /// <param name="question">The user's question.</param>
    /// <param name="results">
    /// Retrieved vector search results, already ordered by relevance.
    /// </param>
    /// <returns>
    /// A fully constructed prompt string ready to be sent to the chat model.
    /// </returns>
    public static string Build(
        string question,
        IReadOnlyList<VectorSearchResult> results)
    {
        var sb = new StringBuilder();

        // System instructions
        sb.AppendLine("You are a technical assistant.");
        sb.AppendLine("Answer ONLY using the provided sources. Do NOT use outside knowledge.");
        sb.AppendLine("Do NOT summarize the document. Answer ONLY the QUESTION.");
        sb.AppendLine("If the answer is not explicitly present in the sources, reply exactly: Not found");
        sb.AppendLine();
        sb.AppendLine("Output format (follow exactly):");
        sb.AppendLine("Answer: <one or two sentences max>");
        sb.AppendLine("Citations: <comma-separated page numbers like Page 1, Page 2>");
        sb.AppendLine();

        // Sources
        sb.AppendLine("Sources:");
        foreach (var result in results)
        {
            var meta = result.Chunk.ChunkMetadata;
            sb.AppendLine(
                $"[Page {meta?.PageNumber}] {result.Chunk.ChunkText}");
        }

        sb.AppendLine();
        sb.AppendLine("Question:");
        sb.AppendLine(question);

        return sb.ToString();
    }
}
