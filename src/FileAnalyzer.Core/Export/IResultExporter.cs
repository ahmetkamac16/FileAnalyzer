using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public interface IResultExporter
    {
        string FormatName { get; }
        string FileExtension { get; }
        string Export(AnalysisResult result, string outputFolder);
    }
}