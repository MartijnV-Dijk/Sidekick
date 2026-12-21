using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class DivineAmountTests
{
    private static readonly LootCurrency Chaos = new("c", 25);

    private static string Readable(string amount) => amount.Replace('\u00a0', ' ');

    [Theory]
    [InlineData(2.456, "61 c · 2.46 div")]
    [InlineData(0.8, "20 c · 0.80 div")]
    [InlineData(0.3, "7.5 c · 0.30 div")]
    [InlineData(0.01, "0.25 c · 0.01 div")]
    public void ShowsTheCurrencyWithDivinesBeside(double divines, string expected) =>
        Assert.Equal(expected, Readable(DivineAmount.Format(divines, Chaos)));

    [Fact]
    public void KeepsTheCurrencyOlderLootWasPricedIn() =>
        Assert.Equal("12 ex · 0.12 div", Readable(DivineAmount.Format(0.12, new LootCurrency("ex", 100))));

    [Fact]
    public void FallsBackToDivinesWithoutAnExchangeRate() => Assert.Equal("0.50 div", Readable(DivineAmount.Format(0.5, null)));

    [Fact]
    public void WrapsOnlyBetweenTheTwoAmounts() =>
        Assert.Equal(["7.5\u00a0c", "·", "0.30\u00a0div"], DivineAmount.Format(0.3, Chaos).Split(' '));
}
