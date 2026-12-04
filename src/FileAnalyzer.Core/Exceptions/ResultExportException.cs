namespace FileAnalyzer.Core.Exceptions
{
    public class ResultExportException : FileAnalyzerException
    {
        public string OutputFolder { get; }

        public ResultExportException(string outputFolder, Exception innerException)
            : base($"The result could not be exported to: {outputFolder}", innerException)
        {
            OutputFolder = outputFolder;
        }
    }
}