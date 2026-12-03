using FileAnalyzer.ConsoleApp.Reporting;
using FileAnalyzer.ConsoleApp.UI;
using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using Microsoft.Extensions.Logging;

namespace FileAnalyzer.ConsoleApp
{
    public class FileAnalyzerApp
    {
        private readonly DocumentFolderService _folderService;
        private readonly DocumentAnalysisService _analysisService;
        private readonly ExtensionMenu _extensionMenu;
        private readonly DocumentSelectionMenu _documentMenu;
        private readonly ConsoleReporter _reporter;
        private readonly ILogger<FileAnalyzerApp> _logger;

        public FileAnalyzerApp(
            DocumentFolderService folderService,
            DocumentAnalysisService analysisService,
            ExtensionMenu extensionMenu,
            DocumentSelectionMenu documentMenu,
            ConsoleReporter reporter,
            ILogger<FileAnalyzerApp> logger)
        {
            _folderService = folderService;
            _analysisService = analysisService;
            _extensionMenu = extensionMenu;
            _documentMenu = documentMenu;
            _reporter = reporter;
            _logger = logger;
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
                    DocumentInfo? document = SelectDocument(extensions);
                    if (document != null)
                    {
                        AnalyzeDocument(document);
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

        private DocumentInfo? SelectDocument(IReadOnlyList<string> extensions)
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
            }
            catch (FileAnalyzerException ex)
            {
                ShowError(ex);
                _logger.LogError(ex, "Failed to analyze file: {FileName}", document.Name);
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