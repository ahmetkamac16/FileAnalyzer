using System;

namespace FileAnalyzer.Core.Exceptions
{
    public class FileReadException : FileAnalyzerException
    {
        public string FilePath { get; }

        public FileReadException(string filePath, Exception innerException)
            : base($"The file could not be read: {filePath}", innerException)
        {
            FilePath = filePath;
        }
    }
}