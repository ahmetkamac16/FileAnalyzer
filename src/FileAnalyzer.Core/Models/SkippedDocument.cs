using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Models
{
    public sealed record SkippedDocument(string FilePath, FileAnalyzerException Error);
}