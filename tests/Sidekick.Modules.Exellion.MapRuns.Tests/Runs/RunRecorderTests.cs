using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class RunRecorderTests
{
    private const long Minute = 60_000;
    private static readonly long Start = new DateTimeOffset(2025, 12, 22, 13, 0, 0, TimeSpan.FromHours(1)).ToUnixTimeMilliseconds();

    private RunRecorder recorder = new();
    private Dictionary<string, MapRun> latestRuns = [];

    private static long At(int minute) => Start + minute * Minute;

    private static ZoneLoaded Zone(int minute, string areaId, long seed, int areaLevel = 79) => new(At(minute), areaId, areaLevel, seed);

    private static ZoneLoaded Hideout(int minute) => Zone(minute, "HideoutLimestone", 1, 65);

    private List<MapRun> Feed(params ClientLogEvent[] events)
    {
        foreach (var logEvent in events)
        {
            foreach (var run in recorder.Handle(logEvent))
            {
                latestRuns[run.Id] = run;
            }
        }

        return [.. latestRuns.Values];
    }

    [Fact]
    public void StartsARunWhenYouEnterAMap()
    {
        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282)));

        Assert.Equal("MapSwampTower", run.AreaId);
        Assert.Equal(79, run.AreaLevel);
        Assert.Equal(2220311282, run.Seed);
        Assert.Equal(Start, run.StartedAt);
        Assert.Equal(1, run.Entries);
        Assert.False(run.Finished);
    }

    [Fact]
    public void CountsOnlyTimeSpentInTheMapNotInTheHideout()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapSwampTower", 2220311282),
            Hideout(3),
            Zone(4, "MapSwampTower", 2220311282),
            Hideout(6)));

        Assert.Equal(5 * Minute, run.ActiveMs);
        Assert.Equal(2, run.Entries);
        Assert.Equal(At(6), run.LastActiveAt);
    }

    [Fact]
    public void CountsSideAreasEnteredFromTheMapAsPartOfTheRun()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapAugury", 118237127, 80),
            Zone(7, "Abyss_Depths2", 2651466307, 81),
            Zone(9, "MapAugury", 118237127, 80),
            Hideout(10)));

        Assert.Equal(10 * Minute, run.ActiveMs);
        Assert.Equal(["Abyss_Depths2"], run.SideAreas);
    }

    [Fact]
    public void DoesNotCountAreasEnteredFromTheHideout()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapAugury", 118237127, 80),
            Hideout(2),
            Zone(3, "Abyss_Hub", 3769464375, 22),
            Hideout(5)));

        Assert.Equal(2 * Minute, run.ActiveMs);
        Assert.Empty(run.SideAreas);
    }

    [Fact]
    public void DoesNotCountCampaignZonesReachedFromAMap()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapCanyon", 2126886773, 80),
            Zone(4, "G2_13", 3743321833, 38),
            Hideout(30)));

        Assert.Equal(4 * Minute, run.ActiveMs);
        Assert.Empty(run.SideAreas);
    }

    [Fact]
    public void PausesTheClockWhileYouAreAfkInAMap()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapPenitentiary", 2564434450, 80),
            new AfkChanged(At(15), true),
            new AfkChanged(At(122), false),
            Hideout(131)));

        Assert.Equal(24 * Minute, run.ActiveMs);
    }

    [Fact]
    public void ResumesTheClockWhenAZoneLoadsWhileStillMarkedAfk()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapPenitentiary", 2564434450, 80),
            new AfkChanged(At(5), true),
            Hideout(60),
            Zone(61, "MapPenitentiary", 2564434450, 80),
            Hideout(64)));

        Assert.Equal(8 * Minute, run.ActiveMs);
    }

    [Fact]
    public void FinishesARunWhenADifferentMapStarts()
    {
        var runs = Feed(
            Zone(0, "MapAugury", 1992657014),
            Hideout(2),
            Zone(6, "MapSpring_", 3195294041, 80));

        Assert.Equal([("MapAugury", true), ("MapSpring_", false)], runs.Select(run => (run.AreaId, run.Finished)));
    }

    [Fact]
    public void TreatsTheSameMapWithANewSeedAsANewRun()
    {
        var runs = Feed(
            Zone(0, "MapAugury", 2826756982, 80),
            Zone(1, "HideoutLimestone", 1, 65),
            Zone(2, "MapAugury", 4258805958));

        Assert.Equal(2, runs.Count);
    }

    [Fact]
    public void CountsDeathsInTheMapButNotInTheHideout()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapMarrow", 2909389944, 80),
            new PlayerSlain(At(1)),
            Hideout(2),
            new PlayerSlain(At(3))));

        Assert.Equal(1, run.Deaths);
    }

    [Fact]
    public void TagsTheRunWithTheLastCharacterThatLevelledUp()
    {
        var run = Assert.Single(Feed(
            new LevelReached(At(0), "Shadow"),
            Zone(1, "MapMarrow", 2909389944, 80)));

        Assert.Equal("Shadow", run.Character);
    }

    [Fact]
    public void StopsTheClockAtTheLastLogLineWhenTheGameRestartsMidMap()
    {
        var run = Assert.Single(Feed(
            Zone(0, "MapRiverhold", 433559990, 80),
            new PlayerSlain(At(4)),
            new GameStarted(At(30)),
            Hideout(31)));

        Assert.Equal(4 * Minute, run.ActiveMs);
    }

    [Fact]
    public void StartsOverWhenTheLogIsReplayedFromTheBeginning()
    {
        Feed(Zone(10, "MapMarrow", 2909389944, 80));

        var runs = Feed(Zone(0, "MapAugury", 118237127, 80));

        Assert.Equal(1, runs.Single(run => run.AreaId == "MapAugury").Entries);
        Assert.False(runs.Single(run => run.AreaId == "MapMarrow").Finished);
    }

    [Fact]
    public void GivesTheSameRunTheSameIdWhenReplayed()
    {
        var firstRun = Assert.Single(Feed(Zone(0, "MapMarrow", 2909389944, 80)));
        recorder = new RunRecorder();
        latestRuns = [];

        var replayedRun = Assert.Single(Feed(Zone(0, "MapMarrow", 2909389944, 80)));

        Assert.Equal(firstRun.Id, replayedRun.Id);
    }

    private static readonly Waystone Tier15 = new()
    {
        Name = "Waystone (Tier 15)",
        Tier = 15,
        MonsterLevel = 79,
        Rarity = "Rare",
        IsCorrupted = false,
        Modifiers = [new WaystoneModifier("#% more Monster Life", 20)],
    };

    [Fact]
    public void AttachesTheWaystoneCheckedBeforeTheMapToThatRun()
    {
        recorder.RememberCheckedWaystone(Tier15, At(-1));

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, 79)));

        Assert.Same(Tier15, run.Waystone);
    }

    [Fact]
    public void AttachesTheWaystoneToAnIrradiatedMapOneLevelAbove()
    {
        recorder.RememberCheckedWaystone(Tier15, At(-1));

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, 80)));

        Assert.Same(Tier15, run.Waystone);
    }

    [Theory]
    [InlineData(78)]
    [InlineData(81)]
    public void IgnoresAWaystoneWhoseMonsterLevelDoesNotFitTheMap(int areaLevel)
    {
        recorder.RememberCheckedWaystone(Tier15, At(-1));

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, areaLevel)));

        Assert.Null(run.Waystone);
    }

    [Fact]
    public void IgnoresAWaystoneCheckedMoreThan30MinutesBefore()
    {
        recorder.RememberCheckedWaystone(Tier15, At(-31));

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, 79)));

        Assert.Null(run.Waystone);
    }

    [Fact]
    public void AttachesAWaystoneCheckedWithinTheSecondTheLogRoundsTheEntryDownTo()
    {
        recorder.RememberCheckedWaystone(Tier15, At(0) + 999);

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, 79)));

        Assert.Same(Tier15, run.Waystone);
    }

    [Fact]
    public void DoesNotAttachToOlderRunsReplayedFromTheLog()
    {
        recorder.RememberCheckedWaystone(Tier15, At(60));

        var run = Assert.Single(Feed(Zone(0, "MapSwampTower", 2220311282, 79)));

        Assert.Null(run.Waystone);
    }

    [Fact]
    public void UsesEachCheckedWaystoneForOneRunOnly()
    {
        recorder.RememberCheckedWaystone(Tier15, At(-1));

        var runs = Feed(
            Zone(0, "MapSwampTower", 2220311282, 79),
            Hideout(5),
            Zone(6, "MapAugury", 118237127, 79));

        Assert.Equal([15, null], runs.Select(run => run.Waystone?.Tier));
    }

    private static readonly LootItem Exalts = new("Exalted Orb", 3, 0.01, new LootCurrency("ex", 100), At(5));

    [Fact]
    public void AddsLootToTheRunYouAreIn()
    {
        Feed(Zone(0, "MapSwampTower", 2220311282));

        var run = recorder.AddLoot(Exalts);

        Assert.Equal([Exalts], run?.Loot);
    }

    [Fact]
    public void AddsLootToTheLastRunAfterYouReturnToTheHideout()
    {
        Feed(Zone(0, "MapSwampTower", 2220311282), Hideout(5));

        Assert.Equal("MapSwampTower", recorder.AddLoot(Exalts)?.AreaId);
    }

    [Fact]
    public void KeepsAddingLootToTheSameRun()
    {
        Feed(Zone(0, "MapSwampTower", 2220311282));
        recorder.AddLoot(Exalts);

        var run = recorder.AddLoot(Exalts with { Name = "Divine Orb" });

        Assert.Equal(["Exalted Orb", "Divine Orb"], run?.Loot?.Select(item => item.Name));
    }

    [Fact]
    public void HasNowhereToPutLootBeforeAnyMap() => Assert.Null(recorder.AddLoot(Exalts));

    [Fact]
    public void KeepsTheLootOnTheRunWhileItContinues()
    {
        Feed(Zone(0, "MapSwampTower", 2220311282));
        recorder.AddLoot(Exalts);

        var run = Assert.Single(Feed(Hideout(6)));

        Assert.Equal([Exalts], run.Loot);
    }

    [Fact]
    public void KeepsTheLootOnTheRunWhenTheNextMapFinishesIt()
    {
        Feed(Zone(0, "MapSwampTower", 2220311282));
        recorder.AddLoot(Exalts);

        var runs = Feed(Hideout(6), Zone(7, "MapAugury", 118237127));

        Assert.Equal([Exalts], runs.Single(run => run.AreaId == "MapSwampTower").Loot);
        Assert.Null(runs.Single(run => run.AreaId == "MapAugury").Loot);
    }
}
