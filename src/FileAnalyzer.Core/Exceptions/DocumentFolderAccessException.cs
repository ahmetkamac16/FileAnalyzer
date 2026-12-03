namespace FileAnalyzer.Core.Exceptions
{
    public class DocumentFolderAccessException : FileAnalyzerException
    {
        public string FolderPath { get; }

        public DocumentFolderAccessException(string folderPath, Exception innerException)
            : base($"The documents folder could not be accessed: {folderPath}", innerException)
        {
            FolderPath = folderPath;
        }
    }
}