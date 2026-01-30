using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Application.Models
{
    // <summary>
    /// Represents the final answer produced by the RAG pipeline plus the sources used.
    /// </summary>
    public sealed class RagAnswer
    {
        /// <summary>The model-generated answer text.</summary>
        public string AnswerText { get; }

        /// <summary>Ordered sources used to produce the answer.</summary>
        public IReadOnlyList<VectorSearchResult> Sources { get; }

        public RagAnswer(string answerText, IReadOnlyList<VectorSearchResult> sources)
        {
            if (string.IsNullOrWhiteSpace(answerText))
                throw new ArgumentException("Answer text cannot be null/empty.", nameof(answerText));

            AnswerText = answerText;
            Sources = sources ?? throw new ArgumentNullException(nameof(sources));
        }
    }
}
