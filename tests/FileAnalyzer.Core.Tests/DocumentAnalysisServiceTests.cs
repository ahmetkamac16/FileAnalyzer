using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using FileAnalyzer.Core.DependencyInjection;

namespace FileAnalyzer.Core.Tests;

public class DocumentAnalysisServiceTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly DocumentAnalysisService _service = new ServiceCollection()
    .AddFileAnalyzerCore()
    .BuildServiceProvider()
    .GetRequiredService<DocumentAnalysisService>();

    public DocumentAnalysisServiceTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private string CreateFile(string name, string content)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void Analyze_TxtFile_ReturnsResult()
    {
        string path = CreateFile("sample.txt", "Elma, elma ve armut! 123");

        AnalysisResult result = _service.Analyze(path);

        Assert.Equal(path, result.FilePath);
        Assert.Equal(3, result.Words.TotalWordCount);
        Assert.Equal(2, result.TotalPunctuationCount);
    }

    [Fact]
    public void Analyze_MissingFile_ThrowsDocumentNotFoundException()
    {
        string path = Path.Combine(_folder, "missing.txt");

        Assert.Throws<DocumentNotFoundException>(() => _service.Analyze(path));
    }

    [Fact]
    public void Analyze_WhitespaceOnlyFile_ThrowsEmptyDocumentException()
    {
        string path = CreateFile("empty.txt", "   \r\n  ");

        Assert.Throws<EmptyDocumentException>(() => _service.Analyze(path));
    }

    [Fact]
    public void Analyze_UnsupportedExtension_ThrowsUnsupportedFileTypeException()
    {
        string path = CreateFile("data.csv", "a,b,c");

        Assert.Throws<UnsupportedFileTypeException>(() => _service.Analyze(path));
    }

    [Fact]
    public void Analyze_CorruptDocx_ThrowsFileReadException()
    {
        string path = CreateFile("broken.docx", "this is not a real Word document");

        Assert.Throws<FileReadException>(() => _service.Analyze(path));
    }

    [Fact]
    public void Analyze_DecomposedTurkishCharacters_AreNormalized()
    {
        string path = CreateFile("decomposed.txt", "s\u0327ehir s\u0327ehir");

        AnalysisResult result = _service.Analyze(path);

        Assert.Equal(new WordFrequency("şehir", 2), result.Words.Frequencies[0]);
    }
}