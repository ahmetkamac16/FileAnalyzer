using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class PunctuationAnalyzerTests
{
    private readonly PunctuationAnalyzer _analyzer = new();

    [Fact]
    public void Analyze_CountsEachMark_SortedByCountThenCharacter()
    {
        var result = _analyzer.Analyze("Merhaba! Nasılsın? İyiyim, sağ ol. Peki; sen: iyi misin?");

        Assert.Equal(new[]
        {
            new PunctuationCount('?', 2),
            new PunctuationCount('!', 1),
            new PunctuationCount(',', 1),
            new PunctuationCount('.', 1),
            new PunctuationCount(':', 1),
            new PunctuationCount(';', 1)
        }, result);
    }

    [Fact]
    public void Analyze_TextWithoutPunctuation_ReturnsEmptyList()
    {
        Assert.Empty(_analyzer.Analyze("elma armut kiraz"));
    }

    [Fact]
    public void Analyze_ApostropheInWord_IsCounted()
    {
        Assert.Equal(new[] { new PunctuationCount('\'', 1) }, _analyzer.Analyze("Bursa'ya"));
    }
}