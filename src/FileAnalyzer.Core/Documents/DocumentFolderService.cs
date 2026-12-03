using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Documents
{
    public class DocumentFolderService
    {
        public string FolderPath { get; }

        public DocumentFolderService(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                throw new ArgumentException("The documents folder path must be provided.", nameof(folderPath));
            }

            FolderPath = folderPath;
        }

        public bool EnsureFolderExists()
        {
            try
            {
                if (Directory.Exists(FolderPath))
                {
                    return false;
                }

                Directory.CreateDirectory(FolderPath);
                return true;
            }
            catch (Exception ex) when (IsFolderAccessError(ex))
            {
                throw new DocumentFolderAccessException(FolderPath, ex);
            }
        }

        public IReadOnlyList<DocumentInfo> GetDocuments(IEnumerable<string> extensions)
        {
            var allowedExtensions = new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);

            try
            {
                return new DirectoryInfo(FolderPath)
                    .EnumerateFiles()
                    .Where(file => allowedExtensions.Contains(file.Extension))
                    .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(file => new DocumentInfo(file.Name, file.FullName, file.Length, file.LastWriteTime))
                    .ToList();
            }
            catch (Exception ex) when (IsFolderAccessError(ex))
            {
                throw new DocumentFolderAccessException(FolderPath, ex);
            }
        }

        private static bool IsFolderAccessError(Exception ex) =>
            ex is IOException
            || ex is UnauthorizedAccessException
            || ex is ArgumentException
            || ex is NotSupportedException;
    }
}