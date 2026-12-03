using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Readers
{
    public class FileReaderFactory
    {
        private readonly IReadOnlyList<IFileReader> _readers;

        public FileReaderFactory(IEnumerable<IFileReader> readers)
        {
            _readers = readers
                .OrderBy(reader => reader.SupportedExtension, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public IEnumerable<string> SupportedExtensions =>
            _readers.Select(reader => reader.SupportedExtension);

        public IFileReader GetReader(string filePath)
        {
            string extension = Path.GetExtension(filePath);

            IFileReader? reader = _readers.FirstOrDefault(r =>
                string.Equals(r.SupportedExtension, extension, StringComparison.OrdinalIgnoreCase));

            if (reader == null)
            {
                throw new UnsupportedFileTypeException(extension);
            }

            return reader;
        }
    }
}