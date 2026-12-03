namespace FileAnalyzer.Core.Models
{
    public sealed record AnalysisResult(
        string FilePath,
        WordAnalysisResult Words,
        IReadOnlyList<PunctuationCount> Punctuation)
    {
        public int TotalPunctuationCount => Punctuation.Sum(p => p.Count);
    }
}