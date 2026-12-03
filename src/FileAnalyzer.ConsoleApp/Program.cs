using System.Text;
using FileAnalyzer.ConsoleApp.Logging;
using FileAnalyzer.ConsoleApp.Reporting;
using FileAnalyzer.ConsoleApp.UI;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

namespace FileAnalyzer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Log.Logger = LoggingSetup.CreateLogger(AppContext.BaseDirectory);

            try
            {
                using IHost host = BuildHost(args);
                var logger = host.Services.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Application started.");
                host.Services.GetRequiredService<FileAnalyzerApp>().Run();
                logger.LogInformation("Application finished.");
            }
            catch (OptionsValidationException ex)
            {
                Console.WriteLine($"Configuration error: {ex.Message}");
                Log.Fatal(ex, "Invalid configuration.");
                WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Log.Fatal(ex, "Unexpected error occurred.");
                WaitForExit();
            }
            finally
            {
                Log.CloseAndFlush();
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

            builder.Services.AddSingleton<ConsoleReporter>();
            builder.Services.AddSingleton<ExtensionMenu>();
            builder.Services.AddSingleton<DocumentSelectionMenu>();
            builder.Services.AddSingleton<FileAnalyzerApp>();

            return builder.Build();
        }

        private static void WaitForExit()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}