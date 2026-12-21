using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class DivineAmountTests
{
    private static readonly LootCurrency Exalted = new("ex", 100);

    [Theory]
    [InlineData(0.12, "12 ex")]
    [InlineData(0.035, "3.5 ex")]
    [InlineData(2.456, "2.46 div")]
    public void ShowsSmallValuesInTheCurrencyAndLargerOnesInDivines(double divines, string expected) =>
        Assert.Equal(expected, DivineAmount.Format(divines, Exalted));

    [Fact]
    public void FallsBackToDivinesWithoutAnExchangeRate() => Assert.Equal("0.50 div", DivineAmount.Format(0.5, null));
}
