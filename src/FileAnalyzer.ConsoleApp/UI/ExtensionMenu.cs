using FileAnalyzer.Core.Readers;

namespace FileAnalyzer.ConsoleApp.UI
{
    public class ExtensionMenu
    {
        private readonly IReadOnlyList<string> _extensions;

        public ExtensionMenu(FileReaderFactory readerFactory)
        {
            _extensions = readerFactory.SupportedExtensions.ToList();
        }

        public IReadOnlyList<string>? Show()
        {
            Console.WriteLine();
            Console.WriteLine("Select the file type you want to analyze:");

            for (int i = 0; i < _extensions.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {_extensions[i]}");
            }

            int allOption = _extensions.Count + 1;
            Console.WriteLine($"{allOption}) All");
            Console.WriteLine("0) Exit");

            int choice = ConsoleInput.ReadChoice(allOption);

            if (choice == 0)
            {
                return null;
            }

            return choice == allOption
                ? _extensions
                : new[] { _extensions[choice - 1] };
        }
    }
}