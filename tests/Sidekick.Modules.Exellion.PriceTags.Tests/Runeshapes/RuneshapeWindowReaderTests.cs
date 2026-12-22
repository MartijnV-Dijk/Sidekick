using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

public class RuneshapeWindowReaderTests
{
    private const double RightEdge = 716;

    private static readonly RecognizedWord Title = new("Ruweshape", 276, 162, 95, 28);

    /// <summary>
    /// Words of one row, each letter ten pixels wide, ending where the window ends every reward.
    /// </summary>
    private static IEnumerable<RecognizedWord> Row(double top, string text, double right = RightEdge)
    {
        var left = right - text.Length * 10;
        foreach (var word in text.Split(' '))
        {
            yield return new RecognizedWord(word, left, top, word.Length * 10, 20);
            left += (word.Length + 1) * 10;
        }
    }

    private static List<(int? Count, string Name)> Read(params IEnumerable<RecognizedWord>[] rows) =>
        RuneshapeWindowReader.Read([Title, .. rows.SelectMany(row => row)]).Select(reward => (reward.Count, reward.Name)).ToList();

    [Fact]
    public void ReadsTheRewardsFromTopToBottom() =>
        Assert.Equal(
            [(1, "Chilling Flux"), (2, "Armourer's Scrap")],
            Read(Row(456, "2x Armourer's Scrap"), Row(272, "1x Chilling Flux")));

    [Theory]
    [InlineData("IX", 1)]
    [InlineData("lx", 1)]
    [InlineData("|x", 1)]
    [InlineData("12x", 12)]
    [InlineData("I0x", 10)]
    [InlineData("0x", null)]
    public void ReadsTheCount(string count, int? expected) =>
        Assert.Equal([(expected, "Exalted Orb")], Read(Row(272, $"{count} Exalted Orb")));

    [Fact]
    public void LeavesTheCountOutWhenItIsUnreadable() =>
        Assert.Equal([(1, "Chilling Flux"), (null, "?? Exalted Orb")], Read(Row(272, "1x Chilling Flux"), Row(330, "?? Exalted Orb")));

    [Fact]
    public void IgnoresIconsReadAsWordsBesideTheReward() =>
        Assert.Equal([(1, "Chilling Flux")], Read(Row(272, "XQ 4x K 1x Chilling Flux")));

    [Fact]
    public void IgnoresTextThatDoesNotEndWhereTheRewardsEnd() =>
        Assert.Equal([(1, "Chilling Flux")], Read(Row(272, "1x Chilling Flux"), Row(600, "old handwriting", right: 400)));

    [Fact]
    public void ReadsNothingFromAnotherWindow() =>
        Assert.Empty(RuneshapeWindowReader.Read([new RecognizedWord("Stash", 276, 162, 95, 28), .. Row(272, "1x Chilling Flux")]));

    [Fact]
    public void ReadsNothingWithoutWords() => Assert.Empty(RuneshapeWindowReader.Read([]));

    [Fact]
    public void KeepsTheHeightOfEachRow()
    {
        var reward = Assert.Single(RuneshapeWindowReader.Read([Title, .. Row(272, "1x Chilling Flux")]));

        Assert.Equal(282, reward.CenterY);
    }
}
