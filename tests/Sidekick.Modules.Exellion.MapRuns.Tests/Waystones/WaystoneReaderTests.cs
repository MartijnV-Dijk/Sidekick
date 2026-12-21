using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.MapRuns.Waystones;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;

public class WaystoneReaderTests
{
    [Fact]
    public void KeepsTierMonsterLevelBonusesAndModifiers()
    {
        var waystone = WaystoneReader.FromItem(TestItems.RareMap());

        Assert.NotNull(waystone);
        Assert.Equal("Waystone (Tier 14)", waystone.Name);
        Assert.Equal(14, waystone.Tier);
        Assert.Equal(78, waystone.MonsterLevel);
        Assert.Equal("Rare", waystone.Rarity);
        Assert.False(waystone.IsCorrupted);
        Assert.Equal(52, waystone.ItemRarity);
        Assert.Equal(9, waystone.PackSize);
        Assert.Equal(23, waystone.MonsterRarity);
        Assert.Equal(95, waystone.DropChance);
        Assert.Equal(2, waystone.Revives);
        Assert.Contains(new WaystoneModifier("#% more Monster Life", 20), waystone.Modifiers);
    }

    [Fact]
    public void StoresALessRollAsTheGameShowsIt()
    {
        var waystone = WaystoneReader.FromItem(TestItems.RareMap());

        Assert.Contains(new WaystoneModifier("#% less effect of Curses on Monsters", 40), waystone!.Modifiers);
    }

    [Fact]
    public void StoresAModifierWithoutANumberWithoutARoll()
    {
        var waystone = WaystoneReader.FromItem(TestItems.RareMap());

        Assert.Contains(new WaystoneModifier("Players are periodically Cursed with Elemental Weakness", null), waystone!.Modifiers);
    }

    [Fact]
    public void MarksCorruptedWaystones()
    {
        var item = TestItems.RareMap();
        item.Properties.Corrupted = true;

        Assert.True(WaystoneReader.FromItem(item)!.IsCorrupted);
    }

    [Fact]
    public void LeavesOutBonusesTheWaystoneLacks()
    {
        var item = TestItems.RareMap();
        item.Properties.ItemRarity = 0;

        Assert.Null(WaystoneReader.FromItem(item)!.ItemRarity);
    }

    [Fact]
    public void KeepsZeroRevivesButLeavesOutRevivesTheWaystoneDoesNotShow()
    {
        var noRevivesLeft = TestItems.RareMap(TestItems.RareMapText.Replace("Revives Available: 2", "Revives Available: 0"));
        var noRevivesLine = TestItems.RareMap(TestItems.RareMapText.Replace("Revives Available: 2 (augmented)", ""));

        Assert.Equal(0, WaystoneReader.FromItem(noRevivesLeft)!.Revives);
        Assert.Null(WaystoneReader.FromItem(noRevivesLine)!.Revives);
    }

    [Fact]
    public void ReturnsNothingForItemsThatAreNotWaystones()
    {
        Assert.Null(WaystoneReader.FromItem(TestItems.Ring()));
    }

    [Fact]
    public void ReturnsNothingForUniqueWaystones()
    {
        Assert.Null(WaystoneReader.FromItem(TestItems.RareMap(rarity: Rarity.Unique)));
    }

    [Fact]
    public void ReturnsNothingForAWaystoneWithoutAMonsterLevel()
    {
        var item = TestItems.RareMap(TestItems.RareMapText.Replace("Monster Level: 78", ""));

        Assert.Null(WaystoneReader.FromItem(item));
    }
}
