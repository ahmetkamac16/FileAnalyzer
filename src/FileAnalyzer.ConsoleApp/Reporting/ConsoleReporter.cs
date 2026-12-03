using FileAnalyzer.Core.Models;
using System;
using System.Linq;

namespace FileAnalyzer.ConsoleApp.Reporting
{
    public class ConsoleReporter
    {
        private const string Separator = "----------------------------------------";

        public void Report(AnalysisResult result)
        {
            PrintHeader(result);
            PrintWordSummary(result);
            PrintRepeatedWords(result);
            PrintPunctuation(result);
        }

        private void PrintHeader(AnalysisResult result)
        {
            Console.WriteLine(Separator);
            Console.WriteLine("File: " + result.FilePath);
            Console.WriteLine(Separator);
        }

        private void PrintWordSummary(AnalysisResult result) 
        {
            Console.WriteLine();
            Console.WriteLine("Word Summary (numbers and conjunctions excluded)");
            Console.WriteLine("  Analyzed words: " + result.Words.TotalWordCount);
            Console.WriteLine("  Distinct words: " + result.Words.DistinctWordCount);
        }

        private void PrintRepeatedWords(AnalysisResult result) 
        {
            var repeatedWords = result.Words.RepeatedWords.ToList();

            Console.WriteLine();
            Console.WriteLine("Repeated Words");

            if (repeatedWords.Count == 0)
            {
                Console.WriteLine("  No repeated words found.");
                return;
            }

            foreach (var item in repeatedWords) 
            {
                Console.WriteLine($"  {item.Word,-20} {item.Count,5}");
            }
        }

        private void PrintPunctuation(AnalysisResult result) 
        {
            Console.WriteLine();
            Console.WriteLine("Punctuation Marks");

            if (result.Punctuation.Count == 0)
            {
                Console.WriteLine("  No punctuation marks found.");
                return;
            }

            foreach (var item in result.Punctuation)
            {
                Console.WriteLine($"  '{item.Mark}' {item.Count,5}");
            }
        }
    }
}
