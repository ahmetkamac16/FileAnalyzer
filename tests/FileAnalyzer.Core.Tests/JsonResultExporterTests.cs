using System.Text.Json;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class JsonResultExporterTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly JsonResultExporter _exporter = new();

    public JsonResultExporterTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private static AnalysisResult CreateResult(params WordFrequency[] words)
    {
        return new AnalysisResult(
            Path.Combine("docs", "ornek.txt"),
            new WordAnalysisResult(words.Sum(w => w.Count), words.Length, words),
            new[] { new PunctuationCount('!', 1) });
    }

    [Fact]
    public void Export_WritesJsonFileWithResult()
    {
        AnalysisResult result = CreateResult(new WordFrequency("elma", 2), new WordFrequency("armut", 1));

        string path = _exporter.Export(result, _folder);

        Assert.True(File.Exists(path));
        Assert.StartsWith("ornek_", Path.GetFileName(path));
        Assert.EndsWith(".json", path);

        using JsonDocument json = JsonDocument.Parse(File.ReadAllText(path));
        JsonElement root = json.RootElement;
        Assert.Equal("ornek.txt", root.GetProperty("fileName").GetString());
        Assert.Equal(3, root.GetProperty("totalWordCount").GetInt32());
        Assert.Equal(2, root.GetProperty("distinctWordCount").GetInt32());
        Assert.Equal("elma", root.GetProperty("words")[0].GetProperty("word").GetString());
        Assert.Equal(2, root.GetProperty("words")[0].GetProperty("count").GetInt32());
        Assert.Equal("!", root.GetProperty("punctuation")[0].GetProperty("mark").GetString());
    }

    [Fact]
    public void Export_TurkishCharacters_AreWrittenWithoutEscaping()
    {
        string path = _exporter.Export(CreateResult(new WordFrequency("çiçek", 1)), _folder);

        Assert.Contains("çiçek", File.ReadAllText(path));
    }

    [Fact]
    public void Export_MissingOutputFolder_IsCreated()
    {
        string outputFolder = Path.Combine(_folder, "Exports", "Nested");

        _exporter.Export(CreateResult(new WordFrequency("elma", 1)), outputFolder);

        Assert.True(Directory.Exists(outputFolder));
    }

    [Fact]
    public void Export_OutputPathIsAFile_ThrowsResultExportException()
    {
        string blockingFile = Path.Combine(_folder, "blocker");
        File.WriteAllText(blockingFile, "not a folder");

        Assert.Throws<ResultExportException>(() =>
            _exporter.Export(CreateResult(new WordFrequency("elma", 1)), blockingFile));
    }
}