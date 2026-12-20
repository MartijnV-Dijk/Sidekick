using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public sealed class MapRunStoreTests : IDisposable
{
    private const string ExellionLine = """{"id":"4292206200-1797725768000","areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797726162000,"activeMs":394000,"entries":2,"deaths":0,"sideAreas":["Abyss_Depths3"],"finished":true}""";

    private const string ExellionLineWithWaystoneAndLoot = """{"id":"4292206200-1797725768000","waystone":{"name":"Waystone (Tier 15)","tier":15,"monsterLevel":80,"rarity":"Rare","isCorrupted":false,"modifiers":[{"matcher":"#% more Monster Life","roll":20}]},"areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797725900000,"activeMs":132000,"entries":1,"deaths":0,"sideAreas":[],"finished":false,"loot":[{"name":"Atziri's Vow","stackSize":1,"divineValue":0.05,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725800000}]}""";

    private readonly TemporaryFolder folder = new();
    private readonly string filePath;
    private readonly MapRunStore store;

    public MapRunStoreTests()
    {
        filePath = folder.File("map-runs.ndjson");
        store = new MapRunStore(filePath, NullLogger<MapRunStore>.Instance);
    }

    public void Dispose() => folder.Dispose();

    private static MapRun Channel(bool finished = true) => new()
    {
        Id = "4292206200-1797725768000",
        AreaId = "MapChannel",
        AreaLevel = 80,
        Seed = 4292206200,
        Character = null,
        StartedAt = 1797725768000,
        LastActiveAt = 1797726162000,
        ActiveMs = 394000,
        Entries = 2,
        Deaths = 0,
        SideAreas = ["Abyss_Depths3"],
        Finished = finished,
    };

    private static MapRun Marrow() => Channel() with { Id = "2909389944-1797700000000", AreaId = "MapMarrow", Seed = 2909389944, SideAreas = [] };

    private string[] Lines() => File.ReadAllLines(filePath);

    [Fact]
    public void WritesARunExactlyAsExellionDoes()
    {
        store.Record([Channel()]);

        Assert.Equal([ExellionLine], Lines());
    }

    [Fact]
    public void WritesNothingWhenTheRunDidNotChange()
    {
        File.WriteAllText(filePath, ExellionLine + "\n");

        store.Record([Channel()]);

        Assert.Equal([ExellionLine], Lines());
    }

    [Fact]
    public void KeepsTheWaystoneAndLootWhenTheLogRebuildsARun()
    {
        File.WriteAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n");

        store.Record([Channel()]);

        Assert.Equal(
            """{"id":"4292206200-1797725768000","waystone":{"name":"Waystone (Tier 15)","tier":15,"monsterLevel":80,"rarity":"Rare","isCorrupted":false,"modifiers":[{"matcher":"#% more Monster Life","roll":20}]},"areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797726162000,"activeMs":394000,"entries":2,"deaths":0,"sideAreas":["Abyss_Depths3"],"finished":true,"loot":[{"name":"Atziri's Vow","stackSize":1,"divineValue":0.05,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725800000}]}""",
            Lines()[^1]);
    }

    [Fact]
    public void KeepsAWaystoneExellionAddedWhileBothAppsRun()
    {
        store.Record([Channel(finished: false)]);
        File.AppendAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n");

        store.Record([Channel()]);

        Assert.Contains("\"waystone\":", Lines()[^1]);
        Assert.Contains("\"finished\":true", Lines()[^1]);
    }

    [Fact]
    public void SkipsDamagedLines()
    {
        File.WriteAllText(filePath, "{\"id\":\n" + ExellionLine + "\n");

        store.Record([Channel()]);

        Assert.Equal(2, Lines().Length);
    }

    [Fact]
    public void CompactsAFileWithManyLinesPerRun()
    {
        File.WriteAllText(filePath, string.Concat(Enumerable.Repeat(ExellionLine + "\n", 4)));

        store.Record([Marrow()]);

        Assert.Equal(2, Lines().Length);
        Assert.Equal(ExellionLine, Lines()[0]);
    }

    [Fact]
    public void ReadsTheFileAgainAfterExellionCompactedIt()
    {
        File.WriteAllText(filePath, string.Concat(Enumerable.Repeat(ExellionLine + "\n", 3)));
        store.Record([Marrow()]);
        File.WriteAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n");

        store.Record([Channel()]);

        Assert.Contains("\"waystone\":", Lines()[^1]);
    }
}
