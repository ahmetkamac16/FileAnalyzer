namespace FileAnalyzer.Core.Options
{
    public sealed class FileAnalyzerOptions
    {
        public const string SectionName = "FileAnalyzer";

        public string DocumentsFolder { get; set; } = string.Empty;
    }
}