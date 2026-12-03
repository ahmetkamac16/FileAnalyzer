using System.Text;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;

namespace FileAnalyzer.Core.Analysis
{
    public class DocumentAnalysisService
    {
        private readonly FileReaderFactory _readerFactory;
        private readonly TextAnalyzer _textAnalyzer;
        private readonly PunctuationAnalyzer _punctuationAnalyzer;

        public DocumentAnalysisService(
            FileReaderFactory readerFactory,
            TextAnalyzer textAnalyzer,
            PunctuationAnalyzer punctuationAnalyzer)
        {
            _readerFactory = readerFactory;
            _textAnalyzer = textAnalyzer;
            _punctuationAnalyzer = punctuationAnalyzer;
        }

        public AnalysisResult Analyze(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new DocumentNotFoundException(filePath);
            }

            IFileReader reader = _readerFactory.GetReader(filePath);
            string text = ReadText(reader, filePath);

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new EmptyDocumentException(filePath);
            }

            WordAnalysisResult words = _textAnalyzer.Analyze(text);
            IReadOnlyList<PunctuationCount> punctuation = _punctuationAnalyzer.Analyze(text);

            return new AnalysisResult(filePath, words, punctuation);
        }

        private static string ReadText(IFileReader reader, string filePath)
        {
            try
            {
                return reader.ReadText(filePath).Normalize(NormalizationForm.FormC);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                throw new DocumentNotFoundException(filePath, ex);
            }
            catch (Exception ex)
            {
                throw new FileReadException(filePath, ex);
            }
        }
    }
}