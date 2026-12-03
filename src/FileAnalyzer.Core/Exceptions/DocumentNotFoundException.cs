namespace FileAnalyzer.Core.Exceptions
{
    public class DocumentNotFoundException : FileAnalyzerException
    {
        public string FilePath { get; }

        public DocumentNotFoundException(string filePath, Exception? innerException = null)
            : base($"The file no longer exists: {filePath}", innerException)
        {
            FilePath = filePath;
        }
    }
}