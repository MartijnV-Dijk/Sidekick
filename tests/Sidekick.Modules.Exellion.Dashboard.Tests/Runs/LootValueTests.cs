using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Runs;

public class LootValueTests
{
    [Fact]
    public void MultipliesTheUnitPriceByTheStackSize() => Assert.Equal(0.12, LootValue.Divines(Loot(stackSize: 12)), 6);

    [Fact]
    public void CountsUnpricedItemsAsZero() => Assert.Equal(0, LootValue.Divines(Loot(divineValue: null)));

    [Fact]
    public void AddsUpARunsLoot() => Assert.Equal(1.1, LootValue.RunDivines(Run(loot: [Loot(stackSize: 10), Divine()])), 6);

    [Fact]
    public void TreatsARunWithoutLootAsZero() => Assert.Equal(0, LootValue.RunDivines(Run()));

    [Theory]
    [InlineData(0.12, "12 ex")]
    [InlineData(0.035, "3.5 ex")]
    [InlineData(2.456, "2.46 div")]
    public void ShowsSmallValuesInTheCurrencyAndLargerOnesInDivines(double divines, string expected) =>
        Assert.Equal(expected, LootValue.Format(divines, Exalted));

    [Fact]
    public void FallsBackToDivinesWithoutAnExchangeRate() => Assert.Equal("0.50 div", LootValue.Format(0.5, null));

    [Fact]
    public void UsesTheExchangeRateOfTheMostRecentLoot()
    {
        DashboardRun[] runs =
        [
            Run(MapRun("a"), loot: [Loot(addedAt: 1, currency: new LootCurrency("ex", 90))]),
            Run(MapRun("b"), loot: [Loot(addedAt: 2, currency: new LootCurrency("ex", 110))]),
        ];

        Assert.Equal(110, LootValue.LatestCurrency(runs)?.PerDivine);
    }

    [Fact]
    public void HasNoExchangeRateWithoutLoot() => Assert.Null(LootValue.LatestCurrency([Run()]));

    [Fact]
    public void DividesLootByTheMapTimeOfRunsThatHaveLoot()
    {
        DashboardRun[] runs =
        [
            Run(MapRun("a") with { ActiveMs = 30 * Minute }, loot: [Loot(divineValue: 1)]),
            Run(MapRun("b") with { ActiveMs = 30 * Minute }, loot: [Loot(divineValue: 2)]),
            Run(MapRun("no-loot") with { ActiveMs = 60 * Minute }),
        ];

        Assert.Equal(3, LootValue.DivinesPerHour(runs)!.Value, 6);
    }

    [Fact]
    public void HasNoRateWhenNothingWasLogged() => Assert.Null(LootValue.DivinesPerHour([Run()]));
}
