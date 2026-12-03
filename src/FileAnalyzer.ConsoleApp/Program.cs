using System.Text;
using FileAnalyzer.ConsoleApp.Logging;
using FileAnalyzer.ConsoleApp.Reporting;
using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Options;
using Microsoft.Extensions.Options;

namespace FileAnalyzer.ConsoleApp
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Log.Logger = LoggingSetup.CreateLogger(AppContext.BaseDirectory);

            try
            {
                using IHost host = BuildHost(args);
                var logger = host.Services.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Application started.");
                Run(host.Services, logger);
                logger.LogInformation("Application finished.");
            }
            catch (OptionsValidationException ex)
            {
                Console.WriteLine($"Configuration error: {ex.Message}");
                Log.Fatal(ex, "Invalid configuration.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Log.Fatal(ex, "Unexpected error occurred.");
            }
            finally
            {
                Log.CloseAndFlush();
                WaitForExit();
            }
        }

        private static IHost BuildHost(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory
            });

            builder.Logging.ClearProviders();
            builder.Services.AddSerilog();
            builder.Services.AddFileAnalyzerCore();
            builder.Services.AddOptions<FileAnalyzerOptions>()
                .Bind(builder.Configuration.GetSection(FileAnalyzerOptions.SectionName))
                .Validate(options => !string.IsNullOrWhiteSpace(options.DocumentsFolder),
                    $"'{FileAnalyzerOptions.SectionName}:DocumentsFolder' must be set in appsettings.json.");

            builder.Services.AddSingleton(services =>
                new DocumentFolderService(services.GetRequiredService<IOptions<FileAnalyzerOptions>>().Value.DocumentsFolder));

            return builder.Build();
        }

        private static void Run(IServiceProvider services, ILogger<Program> logger)
        {
            var factory = services.GetRequiredService<FileReaderFactory>();
            var analysisService = services.GetRequiredService<DocumentAnalysisService>();
            var folderService = services.GetRequiredService<DocumentFolderService>();

            if (!PrepareDocumentsFolder(folderService, logger))
            {
                return;
            }

            string? filePath = SelectFile(factory, folderService.FolderPath);
            
            if (filePath == null)
            {
                Console.WriteLine("No file selected.");
                logger.LogInformation("File selection cancelled by user.");
                return;
            }

            string fileName = Path.GetFileName(filePath);
            logger.LogInformation("File selected: {FileName}", fileName);

            try
            {
                AnalysisResult result = analysisService.Analyze(filePath);

                logger.LogInformation(
                    "File analyzed successfully: {FileName} ({WordCount} words, {DistinctWordCount} distinct, {PunctuationCount} punctuation marks)",
                    fileName, result.Words.TotalWordCount, result.Words.DistinctWordCount, result.TotalPunctuationCount);

                new ConsoleReporter().Report(result);
            }
            catch (UnsupportedFileTypeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Supported types: {string.Join(", ", factory.SupportedExtensions)}");
                logger.LogError(ex, "Unsupported file type selected: {FileName}", fileName);
            }
            catch (FileAnalyzerException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Reason: {ex.InnerException.Message}");
                }
                logger.LogError(ex, "Failed to analyze file: {FileName}", fileName);
            }
        }

        private static bool PrepareDocumentsFolder(DocumentFolderService folderService, ILogger<Program> logger)
        {
            try
            {
                if (folderService.EnsureFolderExists())
                {
                    Console.WriteLine($"Documents folder created: {folderService.FolderPath}");
                    Console.WriteLine("Add the documents you want to analyze to this folder.");
                    Console.WriteLine();
                    logger.LogInformation("Documents folder created: {FolderPath}", folderService.FolderPath);
                }

                return true;
            }
            catch (DocumentFolderAccessException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Reason: {ex.InnerException?.Message}");
                logger.LogError(ex, "Documents folder could not be accessed: {FolderPath}", folderService.FolderPath);
                return false;
            }
        }

        private static string? SelectFile(FileReaderFactory factory, string initialDirectory)
        {
            string patterns = string.Join(";", factory.SupportedExtensions.Select(ext => "*" + ext));

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select a file to analyze";
                dialog.InitialDirectory = initialDirectory;
                dialog.Filter = $"Supported files ({patterns})|{patterns}|All files (*.*)|*.*";

                return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName: null;
            }
        }

        private static void WaitForExit()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

    }
}