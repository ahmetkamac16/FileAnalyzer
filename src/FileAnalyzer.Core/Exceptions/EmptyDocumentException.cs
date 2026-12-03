namespace FileAnalyzer.Core.Exceptions
{
    public class EmptyDocumentException : FileAnalyzerException
    {
        public string FilePath { get; }

        public EmptyDocumentException(string filePath)
            : base($"The file is empty or contains no readable text: {filePath}")
        {
            FilePath = filePath;
        }
    }
}