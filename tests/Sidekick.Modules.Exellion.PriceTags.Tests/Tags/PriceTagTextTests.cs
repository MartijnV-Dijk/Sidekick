using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Tags;

public class PriceTagTextTests
{
    private static readonly LootPrice Rates = new(null, new LootCurrency("c", 25), new LootCurrency("ex", 300));

    [Theory]
    [InlineData(7.13, "7.13\u00a0div")]
    [InlineData(1, "1.00\u00a0div")]
    [InlineData(0.99, "25\u00a0c")]
    [InlineData(0.1, "2.5\u00a0c")]
    [InlineData(0.04, "1.0\u00a0c")]
    [InlineData(0.0396, "12\u00a0ex")]
    [InlineData(0.01, "3.0\u00a0ex")]
    [InlineData(0.00244, "0.73\u00a0ex")]
    [InlineData(0.00001, "<0.01\u00a0ex")]
    public void ShowsTheLargestCurrencyTheValueReaches(double divines, string expected)
    {
        Assert.Equal(expected, PriceTagText.Format(divines, Rates));
    }

    [Fact]
    public void ShowsChaosWithoutAnExaltedRate()
    {
        Assert.Equal("0.25\u00a0c", PriceTagText.Format(0.01, Rates with { Exalted = null }));
    }

    [Fact]
    public void ShowsDivinesWithoutAnExchangeRate()
    {
        Assert.Equal("0.35\u00a0div", PriceTagText.Format(0.35, new LootPrice(null, null)));
    }
}
