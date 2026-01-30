using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OfflineRag.Application.Services
{
    /// <summary>
    /// Parses the LLM output produced by PromptBuilder into structured fields.
    /// This ensures consistent API responses even if the model adds extra whitespace/newlines.
    /// </summary>
    public static class RagOutputParser
    {
        private static readonly Regex AnswerRegex =
            new(@"^\s*Answer:\s*(.+?)\s*$", RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex CitationsRegex =
            new(@"^\s*Citations:\s*(.+?)\s*$", RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex PageRegex =
            new(@"Page\s*(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Parses raw model output into (answerText, pageNumbers).
        /// If parsing fails, falls back safely to the entire output as answer and no citations.
        /// </summary>
        public static (string AnswerText, IReadOnlyList<int> Pages) Parse(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return ("Not found", Array.Empty<int>());

            // Normalize Windows CRLF to LF and trim.
            var normalized = raw.Replace("\r\n", "\n").Trim();

            // Handle exact Not found.
            if (string.Equals(normalized, "Not found", StringComparison.OrdinalIgnoreCase))
                return ("Not found", Array.Empty<int>());

            var answerMatch = AnswerRegex.Match(normalized);
            var citationsMatch = CitationsRegex.Match(normalized);

            var answer = answerMatch.Success ? answerMatch.Groups[1].Value.Trim() : normalized;

            var pages = new List<int>();
            if (citationsMatch.Success)
            {
                var cites = citationsMatch.Groups[1].Value;
                foreach (Match m in PageRegex.Matches(cites))
                {
                    if (int.TryParse(m.Groups[1].Value, out var p))
                        pages.Add(p);
                }
            }


            pages = pages.Distinct().OrderBy(x => x).ToList();
            return (answer, pages);
        }
    }
}
