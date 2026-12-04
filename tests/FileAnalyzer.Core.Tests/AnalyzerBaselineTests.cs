using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class AnalyzerBaselineTests
{
    private const string SampleText = "Elma, elma ve armut! 123";

    [Fact]
    public void TextAnalyzer_ExcludesStopWordsAndNumbers_AndSortsByFrequency()
    {
        var result = new TextAnalyzer(StopWords.Default).Analyze(SampleText);
        Assert.Equal(3, result.TotalWordCount);
        Assert.Equal(2, result.DistinctWordCount);
        Assert.Equal(
            new[] { new WordFrequency("elma", 2), new WordFrequency("armut", 1) },
            result.Frequencies);
    }

    [Fact]
    public void PunctuationAnalyzer_CountsEachMark()
    {
        var result = new PunctuationAnalyzer().Analyze(SampleText);

        Assert.Equal(
            new[] { new PunctuationCount('!', 1), new PunctuationCount(',', 1) },
            result);
    }
}