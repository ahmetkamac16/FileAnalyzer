using System.Text;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class CsvResultExporterTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly CsvResultExporter _exporter = new();

    public CsvResultExporterTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private static AnalysisResult CreateResult(params PunctuationCount[] punctuation)
    {
        var words = new[] { new WordFrequency("elma", 2), new WordFrequency("çiçek", 1) };
        return new AnalysisResult(
            Path.Combine("docs", "ornek.txt"),
            new WordAnalysisResult(3, 2, words),
            punctuation);
    }

    [Fact]
    public void Export_WritesHeaderSummaryWordAndPunctuationRows()
    {
        string path = _exporter.Export(CreateResult(new PunctuationCount('!', 1)), _folder);

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        Assert.Equal(new[]
        {
            "Type,Item,Count",
            "Summary,TotalWords,3",
            "Summary,DistinctWords,2",
            "Summary,TotalPunctuation,1",
            "Word,elma,2",
            "Word,çiçek,1",
            "Punctuation,!,1"
        }, lines);
    }

    [Fact]
    public void Export_ValuesWithSeparatorOrQuote_AreEscaped()
    {
        string path = _exporter.Export(
            CreateResult(new PunctuationCount(',', 2), new PunctuationCount('"', 1)), _folder);

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        Assert.Contains("Punctuation,\",\",2", lines);
        Assert.Contains("Punctuation,\"\"\"\",1", lines);
    }

    [Fact]
    public void Export_FileStartsWithUtf8Bom()
    {
        string path = _exporter.Export(CreateResult(), _folder);

        byte[] bytes = File.ReadAllBytes(path);

        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3));
    }

    [Fact]
    public void Export_OutputPathIsAFile_ThrowsResultExportException()
    {
        string blockingFile = Path.Combine(_folder, "blocker");
        File.WriteAllText(blockingFile, "not a folder");

        Assert.Throws<ResultExportException>(() => _exporter.Export(CreateResult(), blockingFile));
    }
}