using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class RunHistoryTableTests
{
    private static IRenderedComponent<RunHistoryTable> Render(ComponentTestContext context, params DashboardRun[] runs) =>
        context.RenderComponent<RunHistoryTable>(parameters => parameters.Add(table => table.Runs, runs));

    private static List<string> Cells(IRenderedComponent<RunHistoryTable> table, int rowIndex) =>
        table.QueryAll("tbody tr")[rowIndex].QuerySelectorAll("td").Select(cell => cell.ReadableText()).ToList();

    [Fact]
    public void ShowsOneRowPerRunWithReadableMapNamesAndTimes()
    {
        using var context = new ComponentTestContext();
        context.Services.AddSingleton<TimeProvider>(new ZoneTimeProvider(ZoneTimeProvider.Amsterdam));

        var table = Render(
            context,
            Run(MapRun("a", startedAt: 1734715920000) with { AreaId = "MapAugury", AreaLevel = 80, ActiveMs = 10 * Minute, Entries = 2, Deaths = 1, SideAreas = ["Abyss_Depths2"] }),
            Run(MapRun("b") with { AreaId = "MapSpring_" }));

        Assert.Equal(2, table.QueryAll("tbody tr").Count);
        Assert.Equal(["20 Dec 18:32", "Augury", "80", "Not checked", "None logged", "10:00", "2", "1", "Abyss Depths2"], Cells(table, 0));
        Assert.Equal("Spring", Cells(table, 1)[1]);
    }

    [Fact]
    public void OpensAndClosesTheWaystoneDetailsOfARun()
    {
        using var context = new ComponentTestContext();
        var table = Render(context, Run(RareTier14));
        Assert.DoesNotContain("20% more Monster Life", table.Markup);

        table.Query("button").Click();

        Assert.Contains("20% more Monster Life", table.Markup);
        Assert.Equal("true", table.Query("button").GetAttribute("aria-expanded"));

        table.Query("button").Click();

        Assert.DoesNotContain("20% more Monster Life", table.Markup);
        Assert.Equal("false", table.Query("button").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void OffersNoDetailsForRunsWithoutWaystoneOrLoot()
    {
        using var context = new ComponentTestContext();

        var table = Render(context, Run());

        Assert.Empty(table.QueryAll("button"));
    }

    [Fact]
    public void HighlightsTheRunStillInProgressAndRunsWithDeaths()
    {
        using var context = new ComponentTestContext();

        var table = Render(context, Run(MapRun() with { Finished = false, Deaths = 2 }));

        var row = table.Query("tbody tr");
        Assert.Contains("text-yellow-300", row.ClassName);
        Assert.Contains("text-red-400", row.QuerySelectorAll("td")[7].ClassName);
    }

    [Fact]
    public void ShowsTheLootTotalAndItemCountPerRun()
    {
        using var context = new ComponentTestContext();

        var table = Render(context, Run(loot: [Divine(1), Divine(2)]));

        Assert.Equal("50 c · 2.00 div 2 items", Cells(table, 0)[4]);
    }

    [Fact]
    public void UsesTheSingularForOneItem()
    {
        using var context = new ComponentTestContext();

        var table = Render(context, Run(loot: [Loot("Chaos Orb", stackSize: 4, divineValue: 0.004)]));

        Assert.Equal("0.40 c · 0.02 div 1 item", Cells(table, 0)[4]);
    }

    [Fact]
    public void ListsTheLootWhenARunWithoutAWaystoneIsOpened()
    {
        using var context = new ComponentTestContext();
        var table = Render(context, Run(loot: [Divine()]));

        table.Query("button").Click();

        Assert.Equal("25 c · 1.00 div", table.Query("li > span:last-child").ReadableText());
        Assert.Contains("Divine Orb", table.Query("li").TextContent);
    }

    [Fact]
    public void CountsTheTabletsUnderTheWaystone()
    {
        using var context = new ComponentTestContext();

        var table = Render(context, Run(MapRun() with { Tablets = [BreachTablet, IrradiatedTablet] }, RareTier14));

        Assert.Equal("2 tablets", table.Query(".tablet-count").ReadableText());
    }

    [Fact]
    public void ShowsTheTabletsInTheDetailsOfARunWithoutAWaystone()
    {
        using var context = new ComponentTestContext();
        var table = Render(context, Run(MapRun() with { Tablets = [BreachTablet] }));

        table.Query("button").Click();

        Assert.Contains("3 additional Rare Chests", table.Markup);
    }
}
