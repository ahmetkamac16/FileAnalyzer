using System.Text;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public class CsvResultExporter : IResultExporter
    {
        private const char Separator = ',';
        private static readonly Encoding Utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

        public string FormatName => "CSV";
        public string FileExtension => ".csv";

        public string Export(AnalysisResult result, string outputFolder)
        {
            string fileName =
                $"{Path.GetFileNameWithoutExtension(result.FilePath)}_{DateTime.Now:yyyyMMdd_HHmmss}{FileExtension}";
            string content = BuildCsv(result);

            try
            {
                Directory.CreateDirectory(outputFolder);
                string outputPath = Path.Combine(outputFolder, fileName);
                File.WriteAllText(outputPath, content, Utf8WithBom);
                return outputPath;
            }
            catch (Exception ex) when (ex is IOException
                                       || ex is UnauthorizedAccessException
                                       || ex is ArgumentException
                                       || ex is NotSupportedException)
            {
                throw new ResultExportException(outputFolder, ex);
            }
        }

        private static string BuildCsv(AnalysisResult result)
        {
            var builder = new StringBuilder();

            AppendRow(builder, "Type", "Item", "Count");
            AppendRow(builder, "Summary", "TotalWords", result.Words.TotalWordCount.ToString());
            AppendRow(builder, "Summary", "DistinctWords", result.Words.DistinctWordCount.ToString());
            AppendRow(builder, "Summary", "TotalPunctuation", result.TotalPunctuationCount.ToString());

            foreach (WordFrequency word in result.Words.Frequencies)
            {
                AppendRow(builder, "Word", word.Word, word.Count.ToString());
            }

            foreach (PunctuationCount mark in result.Punctuation)
            {
                AppendRow(builder, "Punctuation", mark.Mark.ToString(), mark.Count.ToString());
            }

            return builder.ToString();
        }

        private static void AppendRow(StringBuilder builder, params string[] values)
        {
            builder.AppendLine(string.Join(Separator, values.Select(Escape)));
        }

        private static string Escape(string value)
        {
            bool needsQuotes = value.Contains(Separator)
                               || value.Contains('"')
                               || value.Contains('\n')
                               || value.Contains('\r');

            return needsQuotes
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;
        }
    }
}