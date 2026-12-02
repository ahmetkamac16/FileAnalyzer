using System.Collections.Generic;
using System.Linq;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Analysis
{
    public class PunctuationAnalyzer
    {
        public IReadOnlyList<PunctuationCount> Analyze(string text)
        {
            var counts = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (char.IsPunctuation(c))
                {
                    counts[c] = counts.GetValueOrDefault(c) + 1;
                }
            }

            return counts
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .Select(pair => new PunctuationCount(pair.Key, pair.Value))
                .ToList();
        }
    }
}
