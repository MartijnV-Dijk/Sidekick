using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.MapRuns.Tablets;
using Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Tablets;

public class TabletReaderTests
{
    [Fact]
    public void KeepsNameTypeRarityAndUsesRemaining()
    {
        var checkedTablet = TabletReader.FromItem(TestItems.RareTablet());

        Assert.NotNull(checkedTablet);
        Assert.Equal("Mythic Anthem", checkedTablet.Tablet.Name);
        Assert.Equal("Breach Tablet", checkedTablet.Tablet.Type);
        Assert.Equal("Rare", checkedTablet.Tablet.Rarity);
        Assert.Equal(10, checkedTablet.UsesRemaining);
    }

    [Fact]
    public void KeepsEveryModifierWithItsRollAsTheGameShowsIt()
    {
        var checkedTablet = TabletReader.FromItem(TestItems.RareTablet());

        Assert.Equal(
            [
                new WaystoneModifier("Map contains # additional Rare Chests", 3),
                new WaystoneModifier("Map contains an additional Shrine", null),
                new WaystoneModifier("Deferring Favours at Ritual Altars in Map costs #% reduced Tribute", 28),
            ],
            checkedTablet!.Tablet.Modifiers);
    }

    [Fact]
    public void UsesTheBaseTypeOfAMagicTabletAndGivesItNoName()
    {
        var checkedTablet = TabletReader.FromItem(TestItems.MagicTablet());

        Assert.Null(checkedTablet!.Tablet.Name);
        Assert.Equal("Irradiated Tablet", checkedTablet.Tablet.Type);
        Assert.Equal(1, checkedTablet.UsesRemaining);
    }

    [Fact]
    public void IgnoresATabletWithNoUsesLeft()
    {
        var item = TestItems.RareTablet(TestItems.RareTabletText.Replace("10 uses remaining", "0 uses remaining"));

        Assert.Null(TabletReader.FromItem(item));
    }

    [Fact]
    public void IgnoresOtherItems()
    {
        Assert.Null(TabletReader.FromItem(TestItems.RareMap()));
        Assert.Null(TabletReader.FromItem(TestItems.Ring()));
    }
}
