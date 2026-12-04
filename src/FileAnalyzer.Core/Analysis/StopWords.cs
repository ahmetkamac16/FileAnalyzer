namespace FileAnalyzer.Core.Analysis
{
    public static class StopWords
    {
        public static IReadOnlyList<string> Default { get; } = new[]
        {
            "ve", "ile", "ama", "ancak", "fakat", "lakin", "veya", "yahut", "veyahut",
            "ya", "yani", "de", "da", "ki", "çünkü", "hem", "ne", "ise", "oysa",
            "oysaki", "halbuki", "eğer", "şayet", "madem", "mademki", "yoksa",
            "üstelik", "ayrıca", "hatta", "bile", "dahi", "zira", "nitekim", "gerek", "ister"
        };
    }
}
