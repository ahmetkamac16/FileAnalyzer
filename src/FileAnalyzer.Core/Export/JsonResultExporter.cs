using System.Text.Encodings.Web;
using System.Text.Json;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public class JsonResultExporter : IResultExporter
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string FormatName => "JSON";
        public string FileExtension => ".json";

        public string Export(AnalysisResult result, string outputFolder)
        {
            DateTime exportedAt = DateTime.Now;
            string fileName =
                $"{Path.GetFileNameWithoutExtension(result.FilePath)}_{exportedAt:yyyyMMdd_HHmmss}{FileExtension}";

            var model = new ExportModel(
                Path.GetFileName(result.FilePath),
                result.FilePath,
                exportedAt,
                result.Words.TotalWordCount,
                result.Words.DistinctWordCount,
                result.TotalPunctuationCount,
                result.Words.Frequencies,
                result.Punctuation);

            try
            {
                Directory.CreateDirectory(outputFolder);
                string outputPath = Path.Combine(outputFolder, fileName);
                File.WriteAllText(outputPath, JsonSerializer.Serialize(model, SerializerOptions));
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

        private sealed record ExportModel(
            string FileName,
            string FilePath,
            DateTime AnalyzedAt,
            int TotalWordCount,
            int DistinctWordCount,
            int TotalPunctuationCount,
            IReadOnlyList<WordFrequency> Words,
            IReadOnlyList<PunctuationCount> Punctuation);
    }
}