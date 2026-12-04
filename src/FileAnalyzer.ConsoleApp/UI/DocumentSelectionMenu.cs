using FileAnalyzer.Core.Models;

namespace FileAnalyzer.ConsoleApp.UI
{
    public class DocumentSelectionMenu
    {
        public IReadOnlyList<DocumentInfo>? Show(IReadOnlyList<DocumentInfo> documents)
        {
            int nameWidth = documents.Max(document => document.Name.Length);

            Console.WriteLine();
            for (int i = 0; i < documents.Count; i++)
            {
                DocumentInfo document = documents[i];
                Console.WriteLine(
                    $"{i + 1}) {document.Name.PadRight(nameWidth)}  {FormatSize(document.SizeInBytes),8}  {document.LastModified:yyyy-MM-dd HH:mm}");
            }

            bool canAnalyzeAll = documents.Count > 1;
            int analyzeAllOption = documents.Count + 1;

            if (canAnalyzeAll)
            {
                Console.WriteLine($"{analyzeAllOption}) Analyze all");
            }
            Console.WriteLine("0) Back");

            int choice = ConsoleInput.ReadChoice(canAnalyzeAll ? analyzeAllOption : documents.Count);

            if (choice == 0)
            {
                return null;
            }

            return choice == analyzeAllOption
                ? documents
                : new[] { documents[choice - 1] };
        }

        private static string FormatSize(long sizeInBytes)
        {
            return $"{Math.Ceiling(sizeInBytes / 1024.0)} KB";
        }
    }
}