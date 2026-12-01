using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class AnalyzerBaselineTests
{
    private const string SampleText = "Elma, elma ve armut! 123";

    [Fact]
    public void TextAnalyzer_ExcludesStopWordsAndNumbers_AndSortsByFrequency()
    {
        var result = new AnalysisResult();

        new TextAnalyzer().Analyze(SampleText, result);

        Assert.Equal(3, result.TotalWordCount);
        Assert.Equal(2, result.DistinctWordCount);
        Assert.Equal(new KeyValuePair<string, int>("elma", 2), result.WordFrequencies[0]);
        Assert.Equal(new KeyValuePair<string, int>("armut", 1), result.WordFrequencies[1]);
    }

    [Fact]
    public void PunctuationAnalyzer_CountsEachMark()
    {
        var result = new AnalysisResult();

        new PunctuationAnalyzer().Analyze(SampleText, result);

        Assert.Equal(
            new[] { new KeyValuePair<char, int>('!', 1), new KeyValuePair<char, int>(',', 1) },
            result.PunctuationCounts);
    }
}