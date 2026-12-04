using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;
using FileAnalyzer.Core.Export;

namespace FileAnalyzer.Core.Tests;

public class ServiceCollectionExtensionsTests
{
    private readonly ServiceProvider _provider = new ServiceCollection()
        .AddFileAnalyzerCore()
        .BuildServiceProvider();

    [Fact]
    public void AddFileAnalyzerCore_RegistersAllFileReadersAutomatically()
    {
        var factory = _provider.GetRequiredService<FileReaderFactory>();

        Assert.Equal(new[] { ".docx", ".pdf", ".txt" }, factory.SupportedExtensions);
    }

    [Fact]
    public void AddFileAnalyzerCore_ResolvesDocumentAnalysisService()
    {
        var service = _provider.GetRequiredService<DocumentAnalysisService>();

        Assert.NotNull(service);
    }

    [Fact]
    public void AddFileAnalyzerCore_RegistersResultExportersAutomatically()
    {
        var exporters = _provider.GetServices<IResultExporter>();

        Assert.Contains(exporters, exporter => exporter is JsonResultExporter);
    }
}