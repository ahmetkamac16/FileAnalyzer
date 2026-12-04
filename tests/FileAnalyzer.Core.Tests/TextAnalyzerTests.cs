using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class TextAnalyzerTests
{
    private readonly TextAnalyzer _analyzer = new(StopWords.Default);

    [Fact]
    public void Analyze_DifferentCasing_CountsAsSameWord()
    {
        WordAnalysisResult result = _analyzer.Analyze("Kitap kitap KİTAP");

        Assert.Equal(new[] { new WordFrequency("kitap", 3) }, result.Frequencies);
    }

    [Theory]
    [InlineData("IRMAK ırmak", "ırmak")]
    [InlineData("İSTANBUL istanbul", "istanbul")]
    public void Analyze_TurkishUppercaseLetters_AreLowercasedWithTurkishRules(string text, string expectedWord)
    {
        WordAnalysisResult result = _analyzer.Analyze(text);

        Assert.Equal(new[] { new WordFrequency(expectedWord, 2) }, result.Frequencies);
    }

    [Fact]
    public void Analyze_SuffixAfterApostrophe_IsRemoved()
    {
        WordAnalysisResult result = _analyzer.Analyze("Bursa'ya Bursa’dan bursa");

        Assert.Equal(new[] { new WordFrequency("bursa", 3) }, result.Frequencies);
    }

    [Theory]
    [InlineData("ve")]
    [InlineData("ile")]
    [InlineData("ama")]
    [InlineData("ancak")]
    [InlineData("Ve")]
    public void Analyze_Conjunctions_AreExcluded(string conjunction)
    {
        WordAnalysisResult result = _analyzer.Analyze($"elma {conjunction} armut");

        Assert.Equal(2, result.TotalWordCount);
        Assert.Equal(new[] { "armut", "elma" }, result.Frequencies.Select(f => f.Word));
    }

    [Fact]
    public void Analyze_Numbers_AreExcluded()
    {
        WordAnalysisResult result = _analyzer.Analyze("2026 yılında 3'te 15 kitap");

        Assert.Equal(new[] { "kitap", "yılında" }, result.Frequencies.Select(f => f.Word));
    }

    [Fact]
    public void Analyze_SortsByFrequencyDescending()
    {
        WordAnalysisResult result = _analyzer.Analyze("elma armut elma kiraz elma armut");

        Assert.Equal(
            new[] { new WordFrequency("elma", 3), new WordFrequency("armut", 2), new WordFrequency("kiraz", 1) },
            result.Frequencies);
    }

    [Fact]
    public void Analyze_EqualFrequencies_AreSortedByTurkishAlphabet()
    {
        WordAnalysisResult result = _analyzer.Analyze("dağ çiçek cam inek ılık");

        Assert.Equal(new[] { "cam", "çiçek", "dağ", "ılık", "inek" }, result.Frequencies.Select(f => f.Word));
    }

    [Fact]
    public void Analyze_OnlyNumbersAndConjunctions_ReturnsEmptyResult()
    {
        WordAnalysisResult result = _analyzer.Analyze("123 ve 456 ile");

        Assert.Equal(0, result.TotalWordCount);
        Assert.Equal(0, result.DistinctWordCount);
        Assert.Empty(result.Frequencies);
    }

    [Fact]
    public void RepeatedWords_ContainsOnlyWordsSeenMoreThanOnce()
    {
        WordAnalysisResult result = _analyzer.Analyze("elma elma armut");

        Assert.Equal(new[] { new WordFrequency("elma", 2) }, result.RepeatedWords);
    }
    
    [Fact]
    public void Analyze_CustomStopWords_AreExcluded()
    {
        var analyzer = new TextAnalyzer(new[] { "elma" });

        WordAnalysisResult result = analyzer.Analyze("elma ve armut");

        Assert.Equal(new[] { "armut", "ve" }, result.Frequencies.Select(f => f.Word));
    }

    [Fact]
    public void Constructor_StopWords_AreTrimmedAndLowercasedWithTurkishRules()
    {
        var analyzer = new TextAnalyzer(new[] { "  İLE " });

        WordAnalysisResult result = analyzer.Analyze("elma ile armut");

        Assert.Equal(new[] { "armut", "elma" }, result.Frequencies.Select(f => f.Word));
    }
}