using Bunit;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class WaystoneCellTests
{
    private static IRenderedComponent<WaystoneCell> Render(ComponentTestContext context, Waystone? waystone) =>
        context.RenderComponent<WaystoneCell>(parameters => parameters.Add(cell => cell.Waystone, waystone));

    private static IEnumerable<string> Badges(IRenderedComponent<WaystoneCell> cell) =>
        cell.QueryAll(".flex > span").Select(badge => badge.ReadableText());

    [Fact]
    public void SaysWhenNoWaystoneWasCheckedForTheRun()
    {
        using var context = new ComponentTestContext();

        var cell = Render(context, null);

        Assert.Equal("Not checked", cell.Query("span").ReadableText());
    }

    [Fact]
    public void ShowsTierRarityCorruptionAndBonuses()
    {
        using var context = new ComponentTestContext();

        var cell = Render(context, RareTier14);

        Assert.Equal(["T14", "Rare", "corrupted"], Badges(cell));
        Assert.Equal("2 mods, +52% rarity, +9% pack size", cell.Query(".block").ReadableText());
    }

    [Theory]
    [InlineData("Rare", "text-yellow-300")]
    [InlineData("Magic", "text-blue-300")]
    [InlineData("Normal", "text-stone-300")]
    public void ColoursTheRarity(string rarity, string colour)
    {
        using var context = new ComponentTestContext();

        var cell = Render(context, RareTier14 with { Rarity = rarity });

        Assert.Contains(colour, cell.ElementWithText("span", rarity).ClassName);
    }

    [Fact]
    public void LeavesOutCorruptionAndBonusesTheWaystoneLacks()
    {
        using var context = new ComponentTestContext();

        var cell = Render(context, RareTier14 with { IsCorrupted = false, ItemRarity = null, PackSize = null, Modifiers = [] });

        Assert.Equal(["T14", "Rare"], Badges(cell));
        Assert.Equal("0 mods", cell.Query(".block").ReadableText());
    }
}
