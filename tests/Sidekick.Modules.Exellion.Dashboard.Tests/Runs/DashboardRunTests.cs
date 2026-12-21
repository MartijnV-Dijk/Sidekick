using System.Text.Json;
using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Runs;

public class DashboardRunTests
{
    private const string ExellionLine = """{"id":"4292206200-1797725768000","waystone":{"name":"Waystone (Tier 15)","tier":15,"monsterLevel":80,"rarity":"Rare","isCorrupted":false,"itemRarity":52,"modifiers":[{"matcher":"#% more Monster Life","roll":20},{"matcher":"Monsters are Armoured"}]},"areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797725900000,"activeMs":132000,"entries":1,"deaths":0,"sideAreas":[],"finished":false,"loot":[{"name":"Atziri's Vow","stackSize":1,"divineValue":0.05,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725800000},{"name":"Gloom Loop","stackSize":1,"divineValue":null,"currency":null,"addedAt":1797725850000}]}""";

    private static MapRun Read(string line) => JsonSerializer.Deserialize<MapRun>(line, MapRunStore.JsonOptions)!;

    [Fact]
    public void ReadsTheWaystoneExellionStored()
    {
        var run = DashboardRun.From(Read(ExellionLine));

        Assert.Equal(15, run.Waystone!.Tier);
        Assert.Equal(52, run.Waystone.ItemRarity);
        Assert.Null(run.Waystone.PackSize);
        Assert.Equal([new WaystoneModifier("#% more Monster Life", 20), new WaystoneModifier("Monsters are Armoured", null)], run.Waystone.Modifiers);
    }

    [Fact]
    public void ReadsTheLootExellionStored()
    {
        var run = DashboardRun.From(Read(ExellionLine));

        Assert.Equal(new LootItem("Atziri's Vow", 1, 0.05, new LootCurrency("ex", 412.5), 1797725800000), run.Loot[0]);
        Assert.Equal(new LootItem("Gloom Loop", 1, null, null, 1797725850000), run.Loot[1]);
    }

    [Fact]
    public void HasNoDetailsForARunWithoutWaystoneOrLoot()
    {
        var run = DashboardRun.From(Fixtures.MapRun());

        Assert.False(run.HasDetails);
        Assert.Empty(run.Loot);
    }

    [Fact]
    public void HasDetailsForARunWithOnlyTablets()
    {
        var run = DashboardRun.From(Fixtures.MapRun() with { Tablets = [Fixtures.BreachTablet] });

        Assert.True(run.HasDetails);
        Assert.Equal([Fixtures.BreachTablet], run.Tablets);
    }
}
