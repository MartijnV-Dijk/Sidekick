using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public sealed class MapRunStoreTests : IDisposable
{
    private const string ExellionLine = """{"id":"4292206200-1797725768000","areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797726162000,"activeMs":394000,"entries":2,"deaths":0,"sideAreas":["Abyss_Depths3"],"finished":true}""";

    private const string ExellionLineWithWaystoneAndLoot = """{"id":"4292206200-1797725768000","waystone":{"name":"Waystone (Tier 15)","tier":15,"monsterLevel":80,"rarity":"Rare","isCorrupted":false,"modifiers":[{"matcher":"#% more Monster Life","roll":20}]},"areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797725900000,"activeMs":132000,"entries":1,"deaths":0,"sideAreas":[],"finished":false,"loot":[{"name":"Atziri's Vow","stackSize":1,"divineValue":0.05,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725800000}]}""";

    private const string ExellionLineWithEveryWaystoneDetail = """{"id":"4292206200-1797725768000","waystone":{"name":"Waystone (Tier 14)","tier":14,"monsterLevel":78,"rarity":"Rare","isCorrupted":true,"itemRarity":52,"packSize":9,"monsterRarity":23,"dropChance":95,"revives":0,"modifiers":[{"matcher":"#% more Monster Life","roll":20},{"matcher":"Players are periodically Cursed with Elemental Weakness"},{"matcher":"#% less effect of Curses on Monsters","roll":40},{"matcher":"Monsters have #% increased Critical Hit Chance","roll":2.5}]},"areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797726162000,"activeMs":394000,"entries":2,"deaths":0,"sideAreas":["Abyss_Depths3"],"finished":true}""";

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

    private const string TabletsLine = """{"runId":"4292206200-1797725768000","tablets":[{"name":"Mythic Anthem","type":"Breach Tablet","rarity":"Rare","modifiers":[{"matcher":"Map contains # additional Rare Chests","roll":3},{"matcher":"Map contains an additional Shrine"}]},{"type":"Irradiated Tablet","rarity":"Magic","modifiers":[]}]}""";

    private static readonly IReadOnlyList<Tablet> Tablets =
    [
        new Tablet
        {
            Name = "Mythic Anthem",
            Type = "Breach Tablet",
            Rarity = "Rare",
            Modifiers = [new WaystoneModifier("Map contains # additional Rare Chests", 3), new WaystoneModifier("Map contains an additional Shrine", null)],
        },
        new Tablet { Type = "Irradiated Tablet", Rarity = "Magic", Modifiers = [] },
    ];

    private string[] TabletLines()
    {
        var tabletsPath = folder.File("map-run-tablets.ndjson");
        return File.Exists(tabletsPath) ? File.ReadAllLines(tabletsPath) : [];
    }

    [Fact]
    public void WritesARunExactlyAsExellionDoes()
    {
        store.Record([Channel()]);

        Assert.Equal([ExellionLine], Lines());
    }

    [Fact]
    public void WritesAWaystoneExactlyAsExellionDoes()
    {
        var waystone = new Waystone
        {
            Name = "Waystone (Tier 14)",
            Tier = 14,
            MonsterLevel = 78,
            Rarity = "Rare",
            IsCorrupted = true,
            ItemRarity = 52,
            PackSize = 9,
            MonsterRarity = 23,
            DropChance = 95,
            Revives = 0,
            Modifiers =
            [
                new WaystoneModifier("#% more Monster Life", 20),
                new WaystoneModifier("Players are periodically Cursed with Elemental Weakness", null),
                new WaystoneModifier("#% less effect of Curses on Monsters", 40),
                new WaystoneModifier("Monsters have #% increased Critical Hit Chance", 2.5),
            ],
        };

        store.Record([Channel() with { Waystone = waystone }]);

        Assert.Equal([ExellionLineWithEveryWaystoneDetail], Lines());
    }

    [Fact]
    public void ReadsAWaystoneExellionWroteWithoutChangingIt()
    {
        File.WriteAllText(filePath, ExellionLineWithEveryWaystoneDetail + "\n");

        store.Record([Channel()]);

        Assert.Equal([ExellionLineWithEveryWaystoneDetail], Lines());
    }

    [Fact]
    public void WritesLootExactlyAsExellionDoes()
    {
        LootItem[] loot =
        [
            new("Exalted Orb", 12, 0.0025, new LootCurrency("ex", 412.5), 1797725800000),
            new("Transmutation Orb", 40, 0.000025, new LootCurrency("ex", 412.5), 1797725810000),
            new("Gloom Loop", 1, null, null, 1797725850000),
        ];

        store.Record([Channel() with { Loot = loot }]);

        Assert.Equal(
            """{"id":"4292206200-1797725768000","areaId":"MapChannel","areaLevel":80,"seed":4292206200,"character":null,"startedAt":1797725768000,"lastActiveAt":1797726162000,"activeMs":394000,"entries":2,"deaths":0,"sideAreas":["Abyss_Depths3"],"finished":true,"loot":[{"name":"Exalted Orb","stackSize":12,"divineValue":0.0025,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725800000},{"name":"Transmutation Orb","stackSize":40,"divineValue":0.000025,"currency":{"abbrev":"ex","perDivine":412.5},"addedAt":1797725810000},{"name":"Gloom Loop","stackSize":1,"divineValue":null,"currency":null,"addedAt":1797725850000}]}""",
            Assert.Single(Lines()));
    }

    [Fact]
    public void KeepsTheLootStoredBeforeAnImportWhenMoreIsAdded()
    {
        File.WriteAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n");
        var divine = new LootItem("Divine Orb", 1, 1, new LootCurrency("ex", 412.5), 1797725900000);

        store.Record([Channel() with { Loot = [divine] }]);

        Assert.Equal(["Atziri's Vow", "Divine Orb"], store.ReadAll().Single().Loot!.Select(item => item.Name));
    }

    [Fact]
    public void AddsLootOnlyOnceWhenTheLiveRunAlreadyHasTheStoredLoot()
    {
        var vow = new LootItem("Atziri's Vow", 1, 0.05, new LootCurrency("ex", 412.5), 1797725800000);
        store.Record([Channel() with { Loot = [vow] }]);

        store.Record([Channel() with { Loot = [vow, vow with { AddedAt = 1797725900000 }] }]);

        Assert.Equal(2, store.ReadAll().Single().Loot!.Count);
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

    [Fact]
    public void ReadsTheLatestVersionOfEveryRun()
    {
        File.WriteAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n" + ExellionLine + "\n");
        store.Record([Marrow()]);

        var runs = store.ReadAll();

        Assert.Equal(["MapChannel", "MapMarrow"], runs.Select(run => run.AreaId));
        Assert.True(runs[0].Finished);
    }

    [Fact]
    public void ReadsRunsExellionAppendedSinceTheLastRead()
    {
        store.Record([Marrow()]);
        File.AppendAllText(filePath, ExellionLine + "\n");

        var runs = store.ReadAll();

        Assert.Contains(runs, run => run.AreaId == "MapChannel");
    }

    [Fact]
    public void TellsWhichRunsChanged()
    {
        File.WriteAllText(filePath, ExellionLine + "\n");
        var recordings = new List<IReadOnlyList<MapRun>>();
        store.RunsRecorded += recordings.Add;

        store.Record([Channel(), Marrow()]);

        var recorded = Assert.Single(recordings);
        Assert.Equal(["MapMarrow"], recorded.Select(run => run.AreaId));
    }

    [Fact]
    public void TellsTheChangedRunWithTheWaystoneItKept()
    {
        File.WriteAllText(filePath, ExellionLineWithWaystoneAndLoot + "\n");
        var recordings = new List<IReadOnlyList<MapRun>>();
        store.RunsRecorded += recordings.Add;

        store.Record([Channel()]);

        Assert.NotNull(Assert.Single(Assert.Single(recordings)).Waystone);
    }

    [Fact]
    public void StaysQuietWhenNoRunChanged()
    {
        File.WriteAllText(filePath, ExellionLine + "\n");
        var recordings = new List<IReadOnlyList<MapRun>>();
        store.RunsRecorded += recordings.Add;

        store.Record([Channel()]);

        Assert.Empty(recordings);
    }

    [Fact]
    public void SavesTabletsInTheirOwnFileAndLeavesTheRunAsExellionWritesIt()
    {
        store.Record([Channel() with { Tablets = Tablets }]);

        Assert.Equal([ExellionLine], Lines());
        Assert.Equal([TabletsLine], TabletLines());
    }

    [Fact]
    public void SavesTabletsOnlyWhenTheyChange()
    {
        store.Record([Channel(finished: false) with { Tablets = Tablets }]);

        store.Record([Channel() with { Tablets = Tablets }]);

        Assert.Single(TabletLines());
    }

    [Fact]
    public void KeepsTheTabletsWhenTheLogRebuildsARun()
    {
        store.Record([Channel(finished: false) with { Tablets = Tablets }]);
        var recordings = new List<IReadOnlyList<MapRun>>();
        store.RunsRecorded += recordings.Add;

        store.Record([Channel()]);

        Assert.Single(TabletLines());
        Assert.Equal(Tablets, Assert.Single(Assert.Single(recordings)).Tablets);
    }

    [Fact]
    public void KeepsTheTabletsWhenExellionRewritesTheRun()
    {
        store.Record([Channel(finished: false) with { Tablets = Tablets }]);
        File.AppendAllText(filePath, ExellionLine + "\n");

        var run = Assert.Single(store.ReadAll());

        Assert.True(run.Finished);
        Assert.Equal(Tablets, run.Tablets);
    }

    [Fact]
    public void ReadsTabletsSavedBeforeARestart()
    {
        store.Record([Channel() with { Tablets = Tablets }]);

        var restarted = new MapRunStore(filePath, NullLogger<MapRunStore>.Instance);

        Assert.Equal(["Breach Tablet", "Irradiated Tablet"], Assert.Single(restarted.ReadAll()).Tablets!.Select(tablet => tablet.Type));
    }

    [Fact]
    public void TellsARunWhoseTabletsChanged()
    {
        File.WriteAllText(filePath, ExellionLine + "\n");
        var recordings = new List<IReadOnlyList<MapRun>>();
        store.RunsRecorded += recordings.Add;

        store.Record([Channel() with { Tablets = Tablets }]);

        Assert.Equal(Tablets, Assert.Single(Assert.Single(recordings)).Tablets);
        Assert.Equal([ExellionLine], Lines());
    }
}
