using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Analysis
{
    public class TextAnalyzer
    {
        private static readonly Regex WordPattern =
            new Regex(@"[\p{L}\p{N}]+(?:['’]\p{L}+)?", RegexOptions.Compiled);

        private static readonly CultureInfo TurkishCulture = new CultureInfo("tr-TR");
        private static readonly StringComparer TurkishComparer = StringComparer.Create(TurkishCulture, ignoreCase: false);
        private readonly HashSet<string> _stopWords;

        public TextAnalyzer(IEnumerable<string> stopWords)
        {
            _stopWords = new HashSet<string>(
                stopWords
                    .Where(word => !string.IsNullOrWhiteSpace(word))
                    .Select(word => word.Trim().ToLower(TurkishCulture)));
        }

        public WordAnalysisResult Analyze(string text)
        {
            var frequencies = new Dictionary<string, int>();

            foreach (Match match in WordPattern.Matches(text))
            {
                string word = NormalizeWord(match.Value);

                if (IsNumber(word) || _stopWords.Contains(word))
                {
                    continue;
                }

                frequencies[word] = frequencies.GetValueOrDefault(word) + 1;
            }

            var ordered = frequencies
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key, TurkishComparer)
                .Select(pair => new WordFrequency(pair.Key, pair.Value))
                .ToList();

            return new WordAnalysisResult(frequencies.Values.Sum(), frequencies.Count, ordered);
        }

        private static string NormalizeWord(string rawWord)
        {
            int apostropheIndex = rawWord.IndexOfAny(new[] { '\'', '’' });
            string root = apostropheIndex >= 0 ? rawWord.Substring(0, apostropheIndex) : rawWord;

            return root.ToLower(TurkishCulture);
        }

        private static bool IsNumber(string word) => word.All(char.IsDigit);
    }
}