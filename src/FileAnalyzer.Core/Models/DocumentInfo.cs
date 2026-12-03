namespace FileAnalyzer.Core.Models
{
    public sealed record DocumentInfo(string Name, string FullPath, long SizeInBytes, DateTime LastModified);
}