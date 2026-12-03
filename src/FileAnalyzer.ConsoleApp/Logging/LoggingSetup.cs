using Serilog;
using Serilog.Events;

namespace FileAnalyzer.ConsoleApp.Logging
{
    public static class LoggingSetup
    {
        private const string OutputTemplate =
            "[{Timestamp:yyyy-MM-dd HH:mm:ss}] {LevelName:l} - {Message:lj}{NewLine}{Exception}";

        public static ILogger CreateLogger(string baseDirectory)
        {
            string logFilePath = Path.Combine(baseDirectory, "Logs", "log_.txt");

            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.With<LevelNameEnricher>()
                .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day, outputTemplate: OutputTemplate)
                .CreateLogger();
        }
    }
}