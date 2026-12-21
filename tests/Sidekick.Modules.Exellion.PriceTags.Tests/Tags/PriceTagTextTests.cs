using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Tags;

public class PriceTagTextTests
{
    private static readonly LootCurrency Chaos = new("c", 100);

    [Fact]
    public void ShowsDivinesFromOneUp()
    {
        Assert.Equal("7.13\u00a0div", PriceTagText.Format(7.13, Chaos));
    }

    [Fact]
    public void ShowsSmallerValuesInTheLootCurrency()
    {
        Assert.Equal("0.4\u00a0c", PriceTagText.Format(0.0035, Chaos));
        Assert.Equal("35\u00a0c", PriceTagText.Format(0.35, Chaos));
    }

    [Fact]
    public void ShowsDivinesWithoutAnExchangeRate()
    {
        Assert.Equal("0.35\u00a0div", PriceTagText.Format(0.35, null));
    }
}
