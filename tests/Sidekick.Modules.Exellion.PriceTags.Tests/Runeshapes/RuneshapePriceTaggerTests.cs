using Moq;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

public sealed class RuneshapePriceTaggerTests : IDisposable
{
    private static readonly ScreenImage Picture = new(100, 50, 730, 1040, new byte[730 * 1040 * ScreenImage.BytesPerPixel]);

    private readonly Mock<ITextRecognizer> recognizer = new();
    private readonly RuneshapeTaggerSetup setup;

    public RuneshapePriceTaggerTests()
    {
        setup = new RuneshapeTaggerSetup(recognizer.Object, [new ItemDefinition { Name = "Exalted Orb" }, new ItemDefinition { Name = "Storm Rune" }, new ItemDefinition { Name = "Stone Rune" }]);
        setup.Shows(Picture);
        setup.Prices("Exalted Orb", 0.5);
    }

    public void Dispose() => setup.Dispose();

    private void Reads(params (string Count, string Name, double Top)[] rows) =>
        recognizer.Setup(x => x.ReadWordsAsync(It.IsAny<ScreenImage>())).ReturnsAsync(
        [
            new RecognizedWord("Runeshape", 550, 320, 190, 56),
            .. rows.SelectMany(row => new[] { new RecognizedWord(row.Count, 900, row.Top, 40, 40), new RecognizedWord(row.Name, 960, row.Top, 470, 40) }),
        ]);

    [Fact]
    public async Task PinsTheWholeStacksPriceBesideTheReward()
    {
        Reads(("3x", "Exalted Orb", 580));

        await setup.Tagger.PinAsync();

        Assert.Equal([new PriceTag(830, 350, "Exalted Orb", 1.5, "1.50\u00a0div", PriceTagPlacement.RightOfPoint)], setup.Board.Tags);
    }

    [Fact]
    public async Task ShowsACheapRewardInExalted()
    {
        setup.Prices("Storm Rune", 0.002);
        Reads(("2x", "Storm Rune", 580));

        await setup.Tagger.PinAsync();

        Assert.Equal("4.0\u00a0ex", Assert.Single(setup.Board.Tags).Text);
    }

    [Theory]
    [InlineData("1x", "Stome Rune")]
    [InlineData("0x", "Exalted Orb")]
    public async Task ShowsAQuestionMarkInsteadOfAGuess(string count, string name)
    {
        Reads((count, name, 580));

        await setup.Tagger.PinAsync();

        var tag = Assert.Single(setup.Board.Tags);
        Assert.Equal("?", tag.Text);
        Assert.Null(tag.Divines);
        setup.Pricer.Verify(pricer => pricer.PriceAsync(It.IsAny<Item>()), Times.Never);
    }

    [Theory]
    [InlineData("Storm Rune")]
    [InlineData("Random Currency")]
    public async Task ShowsRewardsWithoutAPoeNinjaPriceAsUnpriced(string name)
    {
        Reads(("1x", name, 580));

        await setup.Tagger.PinAsync();

        var tag = Assert.Single(setup.Board.Tags);
        Assert.Equal((name, null, "no price"), (tag.Name, tag.Divines, tag.Text));
    }

    [Fact]
    public async Task ReplacesTheTagsOfThePreviousPress()
    {
        Reads(("1x", "Exalted Orb", 580), ("1x", "Storm Rune", 700));
        await setup.Tagger.PinAsync();

        Reads(("2x", "Exalted Orb", 580));
        await setup.Tagger.PinAsync();

        Assert.Equal(1, Assert.Single(setup.Board.Tags).Divines);
    }

    [Fact]
    public async Task PinsNothingWhenTheWindowIsNotOpen()
    {
        recognizer.Setup(x => x.ReadWordsAsync(It.IsAny<ScreenImage>())).ReturnsAsync([new RecognizedWord("Stash", 10, 10, 50, 20)]);

        await setup.Tagger.PinAsync();

        Assert.Empty(setup.Board.Tags);
    }

    [Fact]
    public async Task ReadsNothingWhenTheGameCannotBeCaptured()
    {
        setup.Shows(null);

        await setup.Tagger.PinAsync();

        Assert.Empty(setup.Board.Tags);
        recognizer.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task TakesOnePictureAPress()
    {
        Reads(("1x", "Exalted Orb", 580));

        await setup.Tagger.PinAsync();

        setup.Screen.Verify(screen => screen.CaptureTopLeft(It.IsAny<double>(), It.IsAny<double>()), Times.Once);
    }
}
