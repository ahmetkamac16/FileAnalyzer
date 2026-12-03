using FileAnalyzer.ConsoleApp.Logging;
using FileAnalyzer.ConsoleApp.Reporting;
using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;
using System.Text;



namespace FileAnalyzer.ConsoleApp
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            ILogger logger = new FileLogger();
            logger.Info("Application started.");

            try
            {
                Run(logger);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                logger.Error("Unexpected error occurred.", ex);
            }
            finally
            {
                logger.Info("Application finished.");
                WaitForExit();
            }
        }

        private static void Run(ILogger logger)
        {
            using ServiceProvider services = new ServiceCollection()
                .AddFileAnalyzerCore()
                .BuildServiceProvider();

            var factory = services.GetRequiredService<FileReaderFactory>();
            var analysisService = services.GetRequiredService<DocumentAnalysisService>();

            string? filePath = SelectFile(factory);
            if (filePath == null)
            {
                Console.WriteLine("No file selected.");
                logger.Info("File selection cancelled by user.");
                return;
            }

            logger.Info($"File selected: {filePath}");

            try
            {
                AnalysisResult result = analysisService.Analyze(filePath);

                logger.Info($"File analyzed successfully: {Path.GetFileName(filePath)} " +
                            $"({result.Words.TotalWordCount} words, {result.Words.DistinctWordCount} distinct, " +
                            $"{result.TotalPunctuationCount} punctuation marks).");

                new ConsoleReporter().Report(result);
            }
            catch (UnsupportedFileTypeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Supported types: {string.Join(", ", factory.SupportedExtensions)}");
                logger.Error("Unsupported file type selected.", ex);
            }
            catch (FileAnalyzerException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Reason: {ex.InnerException.Message}");
                }
                logger.Error(ex.Message, ex.InnerException ?? ex);
            }
        }

        private static string? SelectFile(FileReaderFactory factory)
        {
            string patterns = string.Join(";", factory.SupportedExtensions.Select(ext => "*" + ext));

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select a file to analyze";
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