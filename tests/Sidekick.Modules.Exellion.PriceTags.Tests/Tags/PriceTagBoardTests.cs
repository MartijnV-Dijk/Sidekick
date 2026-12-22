using Moq;
using Sidekick.Common.Platform;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Tags;

public sealed class PriceTagBoardTests : IDisposable
{
    private readonly ManualTimeProvider clock = new();
    private readonly Mock<IInputProvider> input = new();
    private readonly Mock<IClientLogFollower> follower = new();
    private readonly PriceTagBoard board;
    private readonly List<IReadOnlyList<PriceTag>> changes = [];

    public PriceTagBoardTests()
    {
        board = new PriceTagBoard(clock, input.Object, follower.Object);
        board.Changed += changes.Add;
        board.Initialize();
    }

    public void Dispose() => board.Dispose();

    private static PriceTag Tag(int x, double? divines = 1) => new(x, 100, "Omen of Chance", divines, "");

    [Fact]
    public void PinsATagPerItem()
    {
        board.Pin(Tag(100));
        board.Pin(Tag(200));

        Assert.Equal([100, 200], board.Tags.Select(tag => tag.X));
        Assert.Equal(board.Tags, changes[^1]);
    }

    [Fact]
    public void ReplacesTheTagWhenTheSameItemIsTaggedAgain()
    {
        board.Pin(Tag(100, divines: 1));
        board.Pin(Tag(110, divines: 3));

        var tag = Assert.Single(board.Tags);
        Assert.Equal(3, tag.Divines);
    }

    [Fact]
    public void PinsCloseRowsTogetherInPlaceOfTheOldTags()
    {
        board.Pin(Tag(500));

        board.PinAll([Tag(100), Tag(110)]);

        Assert.Equal([100, 110], board.Tags.Select(tag => tag.X));
        Assert.Equal(board.Tags, changes[^1]);
    }

    [Fact]
    public void ClearsWhenNoTagsArePinnedTogether()
    {
        board.Pin(Tag(100));

        board.PinAll([]);

        Assert.Empty(board.Tags);
        Assert.Empty(changes[^1]);
    }

    [Fact]
    public void ClearsTagsPinnedTogetherAfterFiveQuietMinutes()
    {
        board.PinAll([Tag(100), Tag(110)]);

        clock.Advance(TimeSpan.FromMinutes(5));

        Assert.Empty(board.Tags);
    }

    [Fact]
    public void ClearsEveryTag()
    {
        board.Pin(Tag(100));

        board.Clear();

        Assert.Empty(board.Tags);
        Assert.Empty(changes[^1]);
    }

    [Fact]
    public void SaysNothingWhenThereIsNothingToClear()
    {
        board.Clear();

        Assert.Empty(changes);
    }

    [Fact]
    public void ClearsItselfAfterFiveQuietMinutes()
    {
        board.Pin(Tag(100));

        clock.Advance(TimeSpan.FromMinutes(5));

        Assert.Empty(board.Tags);
    }

    [Fact]
    public void RestartsTheFiveMinutesWithEveryNewTag()
    {
        board.Pin(Tag(100));
        clock.Advance(TimeSpan.FromMinutes(4));

        board.Pin(Tag(200));
        clock.Advance(TimeSpan.FromMinutes(4));

        Assert.Equal(2, board.Tags.Count);
    }

    [Theory]
    [InlineData("Esc")]
    [InlineData("Shift+Esc")]
    public void ClearsWhenEscapeIsPressedInGame(string keybind)
    {
        board.Pin(Tag(100));

        input.Raise(x => x.OnKeyDown += null, keybind);

        Assert.Empty(board.Tags);
    }

    [Fact]
    public void KeepsTheTagsOnOtherKeys()
    {
        board.Pin(Tag(100));

        input.Raise(x => x.OnKeyDown += null, "Alt+D");

        Assert.Single(board.Tags);
    }

    [Fact]
    public void ClearsWhenYouChangeArea()
    {
        board.Pin(Tag(100));

        follower.Raise(x => x.AreaEntered += null);

        Assert.Empty(board.Tags);
    }
}
