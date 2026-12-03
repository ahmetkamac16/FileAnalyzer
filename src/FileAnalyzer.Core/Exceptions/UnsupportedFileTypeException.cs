using System;

namespace FileAnalyzer.Core.Exceptions
{
    public class UnsupportedFileTypeException : FileAnalyzerException
    {
        public string Extension { get; }

        public UnsupportedFileTypeException(string extension)
            : base($"Files with the '{extension}' extension are not supported.")
        {
            Extension = extension;
        }
    }
}