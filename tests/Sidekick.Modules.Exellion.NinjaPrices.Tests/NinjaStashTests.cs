using Sidekick.Apis.PoeNinja.Exchange.Models;
using Sidekick.Apis.PoeNinja.Stash;
using Sidekick.Apis.PoeNinja.Stash.Models;
using Sidekick.Game.Ninja;
using Xunit;

namespace Sidekick.Modules.Exellion.NinjaPrices.Tests;

public class NinjaStashTests
{
    private static NinjaStash Read(ApiStashLine line, ApiStashOverview overview) => new(line, overview)
    {
        DetailsUrl = null,
        Item = new NinjaStashItem { DetailsId = "mageblood-utility-belt", Type = "UniqueAccessories" },
    };

    [Fact]
    public void ReadsAPathOfExile2PriceFromItsPrimaryValueAndRates()
    {
        var overview = new ApiStashOverview
        {
            Core = new ApiExchangeCore { Primary = "divine", Rates = { ["exalted"] = 300, ["chaos"] = 25 } },
        };

        var stash = Read(new ApiStashLine { PrimaryValue = 2 }, overview);

        Assert.Equal((2m, 600m, 50m), (stash.DivineValue, stash.ExaltedValue, stash.ChaosValue));
    }

    [Fact]
    public void KeepsAPathOfExile1PriceAsSent()
    {
        var stash = Read(new ApiStashLine { DivineValue = 2, ExaltedValue = 600, ChaosValue = 50 }, new ApiStashOverview());

        Assert.Equal((2m, 600m, 50m), (stash.DivineValue, stash.ExaltedValue, stash.ChaosValue));
    }
}
