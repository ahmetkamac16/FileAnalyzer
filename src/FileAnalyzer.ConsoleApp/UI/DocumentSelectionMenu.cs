using FileAnalyzer.Core.Models;

namespace FileAnalyzer.ConsoleApp.UI
{
    public class DocumentSelectionMenu
    {
        public DocumentInfo? Show(IReadOnlyList<DocumentInfo> documents)
        {
            int nameWidth = documents.Max(document => document.Name.Length);

            Console.WriteLine();
            for (int i = 0; i < documents.Count; i++)
            {
                DocumentInfo document = documents[i];
                Console.WriteLine(
                    $"{i + 1}) {document.Name.PadRight(nameWidth)}  {FormatSize(document.SizeInBytes),8}  {document.LastModified:yyyy-MM-dd HH:mm}");
            }
            Console.WriteLine("0) Back");

            int choice = ConsoleInput.ReadChoice(documents.Count);

            return choice == 0 ? null : documents[choice - 1];
        }

        private static string FormatSize(long sizeInBytes)
        {
            return $"{Math.Ceiling(sizeInBytes / 1024.0)} KB";
        }
    }
}