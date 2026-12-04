namespace FileAnalyzer.Core.Models
{
    public sealed record BatchAnalysisResult(
        IReadOnlyList<AnalysisResult> Results,
        IReadOnlyList<SkippedDocument> Skipped,
        IReadOnlyList<WordFrequency> CombinedFrequencies)
    {
        public int AnalyzedCount => Results.Count;
        public int TotalWordCount => Results.Sum(result => result.Words.TotalWordCount);
        public int DistinctWordCount => CombinedFrequencies.Count;
        public int TotalPunctuationCount => Results.Sum(result => result.TotalPunctuationCount);
    }
}