namespace FileAnalyzer.Core.Options
{
    public sealed class FileAnalyzerOptions
    {
        public const string SectionName = "FileAnalyzer";

        public string DocumentsFolder { get; set; } = string.Empty;
        public List<string> StopWords { get; set; } = new();
        public string ExportFolder { get; set; } = string.Empty;
    }
}