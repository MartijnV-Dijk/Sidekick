using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests;

public sealed class DashboardPageTests : IDisposable
{
    private const long Day = 24 * 60 * Minute;

    private readonly TemporaryFolder folder = new();
    private readonly MapRunStore store;
    private readonly ComponentTestContext context = new();

    public DashboardPageTests()
    {
        store = new MapRunStore(folder.File("map-runs.ndjson"), NullLogger<MapRunStore>.Instance);
        context.Services.AddSingleton(store);
        context.Services.AddSingleton(Mock.Of<IClientLogFollower>());
    }

    public void Dispose()
    {
        context.Dispose();
        folder.Dispose();
    }

    private IRenderedComponent<DashboardPage> RenderLoaded()
    {
        var page = context.RenderComponent<DashboardPage>();
        page.WaitForAssertion(() => Assert.Empty(page.QueryAll(".animate-spin")));
        return page;
    }

    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    [Fact]
    public void ExplainsHowToGetRunsWhenThereAreNone()
    {
        var page = RenderLoaded();

        Assert.Contains("No map runs yet.", page.Markup);
    }

    [Fact]
    public void SplitsTodaysRunsFromAllRuns()
    {
        store.Record([MapRun("today", Now), MapRun("last-week", Now - 7 * Day)]);

        var page = RenderLoaded();

        Assert.Equal(["1", "2"], page.ValuesOf("Maps run"));
    }

    [Fact]
    public void ShowsTheFiftyMostRecentRuns()
    {
        store.Record(Enumerable.Range(0, 51).Select(index => MapRun($"run-{index}", Now - index * Minute) with { AreaId = $"MapNumber{index}" }));

        var page = RenderLoaded();

        var rows = page.QueryAll("tbody tr");
        Assert.Equal(50, rows.Count);
        Assert.Contains("Number0", rows[0].TextContent);
        Assert.DoesNotContain(rows, row => row.TextContent.Contains("Number50"));
    }

    [Fact]
    public void AddsRunsAsTheyAreRecorded()
    {
        var page = RenderLoaded();

        store.Record([MapRun("live") with { AreaId = "MapMarrow" }]);

        page.WaitForAssertion(() => Assert.Contains("Marrow", page.Markup));
    }

    [Fact]
    public void UpdatesARunThatChanges()
    {
        store.Record([MapRun("live") with { Deaths = 0 }]);
        var page = RenderLoaded();

        store.Record([MapRun("live") with { Deaths = 3 }]);

        page.WaitForAssertion(() => Assert.Equal(["3", "3"], page.ValuesOf("Deaths")));
    }

    [Fact]
    public void OffersTheClientLogImport()
    {
        var page = RenderLoaded();

        Assert.Single(page.QueryAll("button"), button => button.ReadableText() == "Import past runs");
    }

    [Fact]
    public void StopsListeningWhenClosed()
    {
        var page = RenderLoaded();

        page.Instance.Dispose();
        store.Record([MapRun("after-close") with { AreaId = "MapMarrow" }]);

        Assert.DoesNotContain("Marrow", page.Markup);
    }
}
