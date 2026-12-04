using FileAnalyzer.ConsoleApp.Reporting;
using FileAnalyzer.ConsoleApp.UI;
using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using Microsoft.Extensions.Logging;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Options;
using Microsoft.Extensions.Options;

namespace FileAnalyzer.ConsoleApp
{
    public class FileAnalyzerApp
    {
        private readonly DocumentFolderService _folderService;
        private readonly DocumentAnalysisService _analysisService;
        private readonly ExtensionMenu _extensionMenu;
        private readonly DocumentSelectionMenu _documentMenu;
        private readonly ConsoleReporter _reporter;
        private readonly BatchAnalysisService _batchAnalysisService;
        private readonly BatchSummaryReporter _batchReporter;
        private readonly ILogger<FileAnalyzerApp> _logger;
        private readonly ExportMenu _exportMenu;
        private readonly string _exportFolder;

        public FileAnalyzerApp(
            DocumentFolderService folderService,
            DocumentAnalysisService analysisService,
            ExtensionMenu extensionMenu,
            DocumentSelectionMenu documentMenu,
            ConsoleReporter reporter,
            ExportMenu exportMenu,
            BatchAnalysisService batchAnalysisService,
            BatchSummaryReporter batchReporter,
            IOptions<FileAnalyzerOptions> options,
            ILogger<FileAnalyzerApp> logger)
        {
            _folderService = folderService;
            _analysisService = analysisService;
            _extensionMenu = extensionMenu;
            _documentMenu = documentMenu;
            _reporter = reporter;
            _batchAnalysisService = batchAnalysisService;
            _batchReporter = batchReporter;
            _logger = logger;
            _exportMenu = exportMenu;
            _exportFolder = options.Value.ExportFolder;
        }

        public void Run()
        {
            if (!PrepareDocumentsFolder())
            {
                ConsoleInput.WaitForKeyToExit();
                return;
            }

            while (true)
            {
                IReadOnlyList<string>? extensions = _extensionMenu.Show();
                if (extensions == null)
                {
                    return;
                }

                try
                {
                    IReadOnlyList<DocumentInfo>? selected = SelectDocuments(extensions);

                    if (selected == null)
                    {
                        continue;
                    }

                    if (selected.Count == 1)
                    {
                        AnalyzeDocument(selected[0]);
                    }
                    else
                    {
                        AnalyzeAll(selected);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("An unexpected error occurred. Details were written to the log file.");
                    _logger.LogError(ex, "Unexpected error while processing {Extensions}", string.Join(", ", extensions));
                }
            }
        }

        private bool PrepareDocumentsFolder()
        {
            try
            {
                if (_folderService.EnsureFolderExists())
                {
                    Console.WriteLine($"Documents folder created: {_folderService.FolderPath}");
                    Console.WriteLine("Add the documents you want to analyze to this folder.");
                    _logger.LogInformation("Documents folder created: {FolderPath}", _folderService.FolderPath);
                }

                return true;
            }
            catch (DocumentFolderAccessException ex)
            {
                ShowError(ex);
                _logger.LogError(ex, "Documents folder could not be accessed: {FolderPath}", _folderService.FolderPath);
                return false;
            }
        }

        private IReadOnlyList<DocumentInfo>? SelectDocuments(IReadOnlyList<string> extensions)
        {
            IReadOnlyList<DocumentInfo> documents;

            if (!PrepareDocumentsFolder())
            {
                return null;
            }

            try
            {
                documents = _folderService.GetDocuments(extensions);
            }
            catch (DocumentFolderAccessException ex)
            {
                ShowError(ex);
                _logger.LogError(ex, "Documents folder could not be read: {FolderPath}", _folderService.FolderPath);
                return null;
            }

            if (documents.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine($"No {string.Join(", ", extensions)} files found in {_folderService.FolderPath}.");
                _logger.LogInformation("No documents found for {Extensions} in {FolderPath}",
                    string.Join(", ", extensions), _folderService.FolderPath);
                return null;
            }

            return _documentMenu.Show(documents);
        }

        private void AnalyzeDocument(DocumentInfo document)
        {
            _logger.LogInformation("File selected: {FileName}", document.Name);

            try
            {
                AnalysisResult result = _analysisService.Analyze(document.FullPath);

                _logger.LogInformation(
                    "File analyzed successfully: {FileName} ({WordCount} words, {DistinctWordCount} distinct, {PunctuationCount} punctuation marks)",
                    document.Name, result.Words.TotalWordCount, result.Words.DistinctWordCount, result.TotalPunctuationCount);

                Console.WriteLine();
                _reporter.Report(result);
                OfferExport(result);
            }
            catch (FileAnalyzerException ex)
            {
                ShowError(ex);
                _logger.LogError(ex, "Failed to analyze file: {FileName}", document.Name);
            }
        }

        private void AnalyzeAll(IReadOnlyList<DocumentInfo> documents)
        {
            _logger.LogInformation("Batch analysis started for {DocumentCount} documents", documents.Count);

            BatchAnalysisResult batch = _batchAnalysisService.Analyze(documents.Select(document => document.FullPath));

            foreach (SkippedDocument skipped in batch.Skipped)
            {
                _logger.LogWarning(skipped.Error, "Skipped in batch analysis: {FileName}", Path.GetFileName(skipped.FilePath));
            }

            _logger.LogInformation(
                "Batch analysis completed: {AnalyzedCount} analyzed, {SkippedCount} skipped, {WordCount} words",
                batch.AnalyzedCount, batch.Skipped.Count, batch.TotalWordCount);

            Console.WriteLine();
            _batchReporter.Report(batch);
        }

        private void OfferExport(AnalysisResult result)
        {
            IResultExporter? exporter = _exportMenu.Show();
            if (exporter == null)
            {
                return;
            }

            try
            {
                string exportPath = exporter.Export(result, _exportFolder);
                Console.WriteLine($"Result exported: {exportPath}");
                _logger.LogInformation("Result exported as {Format}: {ExportPath}", exporter.FormatName, exportPath);
            }
            catch (FileAnalyzerException ex)
            {
                ShowError(ex);
                _logger.LogError(ex, "Failed to export result as {Format} for {FileName}",
                    exporter.FormatName, Path.GetFileName(result.FilePath));
            }
        }

        private static void ShowError(FileAnalyzerException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Reason: {ex.InnerException.Message}");
            }
        }
    }
}