using FileAnalyzer.Core.Export;

namespace FileAnalyzer.ConsoleApp.UI
{
    public class ExportMenu
    {
        private readonly IReadOnlyList<IResultExporter> _exporters;

        public ExportMenu(IEnumerable<IResultExporter> exporters)
        {
            _exporters = exporters
                .OrderBy(exporter => exporter.FormatName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public IResultExporter? Show()
        {
            Console.WriteLine();
            Console.WriteLine("Export the result:");

            for (int i = 0; i < _exporters.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {_exporters[i].FormatName}");
            }
            Console.WriteLine("0) Skip");

            int choice = ConsoleInput.ReadChoice(_exporters.Count);

            return choice == 0 ? null : _exporters[choice - 1];
        }
    }
}