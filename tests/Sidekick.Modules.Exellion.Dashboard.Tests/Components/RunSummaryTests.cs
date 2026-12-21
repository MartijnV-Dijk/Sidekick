using Bunit;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class RunSummaryTests
{
    private static IRenderedComponent<RunSummary> Render(ComponentTestContext context, params DashboardRun[] runs) =>
        context.RenderComponent<RunSummary>(parameters => parameters
            .Add(summary => summary.Title, "Today")
            .Add(summary => summary.Runs, runs));

    [Fact]
    public void AddsUpRunsMapTimeAverageRunTimeAndDeaths()
    {
        using var context = new ComponentTestContext();

        var summary = Render(
            context,
            Run(MapRun("a") with { ActiveMs = 4 * Minute, Deaths = 1 }),
            Run(MapRun("b") with { ActiveMs = 8 * Minute, Deaths = 2 }));

        Assert.Equal("Today", summary.Query("h2").ReadableText());
        Assert.Equal("2", summary.ValueOf("Maps run"));
        Assert.Equal("12:00", summary.ValueOf("Time in maps"));
        Assert.Equal("6:00", summary.ValueOf("Average run"));
        Assert.Equal("3", summary.ValueOf("Deaths"));
    }

    [Fact]
    public void ShowsZerosWhenThereAreNoRuns()
    {
        using var context = new ComponentTestContext();

        var summary = Render(context);

        Assert.Equal("0:00", summary.ValueOf("Average run"));
    }

    [Fact]
    public void ShowsLootValueAndLootPerMapHour()
    {
        using var context = new ComponentTestContext();

        var summary = Render(context, Run(MapRun() with { ActiveMs = 30 * Minute }, loot: [Divine()]));

        Assert.Equal("25 c · 1.00 div", summary.ValueOf("Loot value"));
        Assert.Equal("50 c · 2.00 div", summary.ValueOf("Loot per map hour"));
    }

    [Fact]
    public void ShowsADashWhenNoLootWasLogged()
    {
        using var context = new ComponentTestContext();

        var summary = Render(context, Run());

        Assert.Equal("–", summary.ValueOf("Loot value"));
        Assert.Equal("–", summary.ValueOf("Loot per map hour"));
    }
}
