namespace FileAnalyzer.Core.Exceptions
{
    public abstract class FileAnalyzerException : Exception
    {
        protected FileAnalyzerException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}