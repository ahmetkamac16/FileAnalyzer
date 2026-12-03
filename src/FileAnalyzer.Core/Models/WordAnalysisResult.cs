namespace FileAnalyzer.Core.Models
{
    public sealed record WordAnalysisResult(
        int TotalWordCount,
        int DistinctWordCount,
        IReadOnlyList<WordFrequency> Frequencies)
    {
        public IEnumerable<WordFrequency> RepeatedWords => Frequencies.Where(f => f.Count > 1);
    }
}