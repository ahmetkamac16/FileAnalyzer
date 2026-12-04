using FileAnalyzer.Core.Models;

namespace FileAnalyzer.ConsoleApp.Reporting
{
    public class BatchSummaryReporter
    {
        private const string Separator = "----------------------------------------";
        private const int TopWordCount = 10;

        public void Report(BatchAnalysisResult batch)
        {
            Console.WriteLine(Separator);
            Console.WriteLine("Batch Summary");
            Console.WriteLine(Separator);

            PrintDocuments(batch);
            PrintTotals(batch);
            PrintTopWords(batch);
            PrintSkipped(batch);
        }

        private static void PrintDocuments(BatchAnalysisResult batch)
        {
            Console.WriteLine();
            Console.WriteLine("Documents");

            if (batch.Results.Count == 0)
            {
                Console.WriteLine("  No documents could be analyzed.");
                return;
            }

            int nameWidth = Math.Max("File".Length, batch.Results.Max(result => Path.GetFileName(result.FilePath).Length));

            Console.WriteLine($"  {"File".PadRight(nameWidth)}  {"Words",8}  {"Distinct",8}  {"Punct.",8}");
            foreach (AnalysisResult result in batch.Results)
            {
                Console.WriteLine(
                    $"  {Path.GetFileName(result.FilePath).PadRight(nameWidth)}  {result.Words.TotalWordCount,8}  {result.Words.DistinctWordCount,8}  {result.TotalPunctuationCount,8}");
            }
        }

        private static void PrintTotals(BatchAnalysisResult batch)
        {
            Console.WriteLine();
            Console.WriteLine("Totals");
            Console.WriteLine($"  Analyzed documents: {batch.AnalyzedCount}");
            Console.WriteLine($"  Skipped documents:  {batch.Skipped.Count}");
            Console.WriteLine($"  Total words:        {batch.TotalWordCount}");
            Console.WriteLine($"  Distinct words:     {batch.DistinctWordCount}");
            Console.WriteLine($"  Punctuation marks:  {batch.TotalPunctuationCount}");
        }

        private static void PrintTopWords(BatchAnalysisResult batch)
        {
            Console.WriteLine();
            Console.WriteLine($"Top {TopWordCount} Words (all documents)");

            if (batch.CombinedFrequencies.Count == 0)
            {
                Console.WriteLine("  No words found.");
                return;
            }

            foreach (WordFrequency item in batch.CombinedFrequencies.Take(TopWordCount))
            {
                Console.WriteLine($"  {item.Word,-20} {item.Count,5}");
            }
        }

        private static void PrintSkipped(BatchAnalysisResult batch)
        {
            if (batch.Skipped.Count == 0)
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Skipped Documents");
            foreach (SkippedDocument skipped in batch.Skipped)
            {
                Console.WriteLine($"  {Path.GetFileName(skipped.FilePath)}: {skipped.Error.Message}");
            }
        }
    }
}