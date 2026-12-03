using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Tests;

public class DocumentFolderServiceTests : IDisposable
{
    private readonly string _root =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly string _documentsFolder;
    private readonly DocumentFolderService _service;

    public DocumentFolderServiceTests()
    {
        Directory.CreateDirectory(_root);
        _documentsFolder = Path.Combine(_root, "Documents");
        _service = new DocumentFolderService(_documentsFolder);
    }

    public void Dispose()
    {
        Directory.Delete(_root, recursive: true);
    }

    private void CreateFile(string name, string content = "content")
    {
        Directory.CreateDirectory(_documentsFolder);
        File.WriteAllText(Path.Combine(_documentsFolder, name), content);
    }

    [Fact]
    public void Constructor_EmptyPath_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new DocumentFolderService("  "));
    }

    [Fact]
    public void EnsureFolderExists_MissingFolder_CreatesItAndReturnsTrue()
    {
        bool created = _service.EnsureFolderExists();

        Assert.True(created);
        Assert.True(Directory.Exists(_documentsFolder));
    }

    [Fact]
    public void EnsureFolderExists_ExistingFolder_ReturnsFalse()
    {
        Directory.CreateDirectory(_documentsFolder);

        bool created = _service.EnsureFolderExists();

        Assert.False(created);
    }

    [Fact]
    public void GetDocuments_SingleExtension_ReturnsMatchingFilesIgnoringCase()
    {
        CreateFile("a.txt");
        CreateFile("B.TXT");
        CreateFile("c.pdf");
        CreateFile("d.csv");

        var documents = _service.GetDocuments(new[] { ".txt" });

        Assert.Equal(new[] { "a.txt", "B.TXT" }, documents.Select(d => d.Name));
    }

    [Fact]
    public void GetDocuments_MultipleExtensions_ReturnsAllMatchingFiles()
    {
        CreateFile("a.txt");
        CreateFile("b.pdf");
        CreateFile("c.docx");
        CreateFile("d.csv");

        var documents = _service.GetDocuments(new[] { ".txt", ".docx", ".pdf" });

        Assert.Equal(new[] { "a.txt", "b.pdf", "c.docx" }, documents.Select(d => d.Name));
    }

    [Fact]
    public void GetDocuments_ReturnsSizeAndLastModified()
    {
        CreateFile("note.txt", "hello");
        string path = Path.Combine(_documentsFolder, "note.txt");

        var document = Assert.Single(_service.GetDocuments(new[] { ".txt" }));

        Assert.Equal(path, document.FullPath);
        Assert.Equal(5, document.SizeInBytes);
        Assert.Equal(File.GetLastWriteTime(path), document.LastModified);
    }

    [Fact]
    public void GetDocuments_EmptyFolder_ReturnsEmptyList()
    {
        Directory.CreateDirectory(_documentsFolder);

        var documents = _service.GetDocuments(new[] { ".txt" });

        Assert.Empty(documents);
    }

    [Fact]
    public void GetDocuments_MissingFolder_ThrowsDocumentFolderAccessException()
    {
        Assert.Throws<DocumentFolderAccessException>(() => _service.GetDocuments(new[] { ".txt" }));
    }
}