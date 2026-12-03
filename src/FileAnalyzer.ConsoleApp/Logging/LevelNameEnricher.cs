using Serilog.Core;
using Serilog.Events;

namespace FileAnalyzer.ConsoleApp.Logging
{
    public class LevelNameEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string levelName = logEvent.Level switch
            {
                LogEventLevel.Verbose => "TRACE",
                LogEventLevel.Debug => "DEBUG",
                LogEventLevel.Information => "INFO",
                LogEventLevel.Warning => "WARN",
                LogEventLevel.Error => "ERROR",
                _ => "FATAL"
            };

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("LevelName", levelName));
        }
    }
}