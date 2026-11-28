using System;

namespace FileAnalyzer.ConsoleApp.Logging
{
    public interface ILogger
    {
        void Info(string message);
        void Error(string message, Exception exception);
    }
}
