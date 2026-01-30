namespace OfflineRag.Application.Interfaces;

/// <summary>
/// Generates natural-language responses using an offline chat-capable LLM.
/// </summary>
/// <remarks>
/// This interface represents the final step of the RAG pipeline:
/// transforming retrieved, grounded information into a readable answer.
///
/// <para>
/// <b>Example (Phase 0):</b>
/// </para>
/// <para>
/// User question:
/// <code>
/// "What is the normal operating pressure?"
/// </code>
/// </para>
/// <para>
/// Retrieved context (from vector search):
/// <code>
/// [Page 12] The normal operating pressure is 160 bar.
/// [Page 13] Safety valves open automatically if pressure exceeds limits.
/// </code>
/// </para>
/// <para>
/// The Application layer builds a prompt such as:
/// <code>
/// You are a technical assistant.
/// Answer ONLY using the provided sources.
/// If the answer is not present, say "Not found".
///
/// Sources:
/// [Page 12] The normal operating pressure is 160 bar.
/// [Page 13] Safety valves open automatically if pressure exceeds limits.
///
/// Question:
/// What is the normal operating pressure?
/// </code>
/// </para>
/// <para>
/// The Application layer then calls:
/// <code>
/// string answer = await chatCompletionService.CompleteAsync(prompt);
/// </code>
/// </para>
/// <para>
/// The implementation (Infrastructure layer) decides <i>how</i> the model is invoked
/// (e.g., via Ollama over localhost HTTP), while the Application layer controls
/// <i>what</i> is asked and <i>why</i>.
/// </para>
/// </remarks>
public interface IChatCompletionService
{
    /// <summary>
    /// Produces a completion for a fully constructed prompt.
    /// </summary>
    /// <param name="prompt">
    /// The full prompt sent to the language model.
    /// This prompt is expected to already contain:
    /// - System instructions (e.g., answer only from sources)
    /// - Retrieved context (chunks with page citations)
    /// - The user question
    /// </param>
    /// <param name="ct">
    /// A <see cref="CancellationToken"/> used to cooperatively cancel the operation.
    /// This allows inference to stop if the client disconnects, a timeout occurs,
    /// or the application is shutting down.
    /// </param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// When awaited, the task yields the model's generated text response.
    /// </returns>
    Task<string> CompleteAsync(string prompt, CancellationToken ct = default);
}
