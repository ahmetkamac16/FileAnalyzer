using System.Globalization;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Analysis
{
    public class BatchAnalysisService
    {
        private static readonly StringComparer TurkishComparer =
            StringComparer.Create(new CultureInfo("tr-TR"), ignoreCase: false);

        private readonly DocumentAnalysisService _analysisService;

        public BatchAnalysisService(DocumentAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        public BatchAnalysisResult Analyze(IEnumerable<string> filePaths)
        {
            var results = new List<AnalysisResult>();
            var skipped = new List<SkippedDocument>();

            foreach (string filePath in filePaths)
            {
                try
                {
                    results.Add(_analysisService.Analyze(filePath));
                }
                catch (FileAnalyzerException ex)
                {
                    skipped.Add(new SkippedDocument(filePath, ex));
                }
            }

            var combinedFrequencies = results
                .SelectMany(result => result.Words.Frequencies)
                .GroupBy(frequency => frequency.Word)
                .Select(group => new WordFrequency(group.Key, group.Sum(frequency => frequency.Count)))
                .OrderByDescending(frequency => frequency.Count)
                .ThenBy(frequency => frequency.Word, TurkishComparer)
                .ToList();

            return new BatchAnalysisResult(results, skipped, combinedFrequencies);
        }
    }
}