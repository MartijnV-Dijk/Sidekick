using Moq;
using Sidekick.Apis.PoeNinja.Exchange;
using Sidekick.Apis.PoeNinja.Exchange.Models;
using Sidekick.Apis.PoeNinja.Stash;
using Sidekick.Apis.PoeNinja.Stash.Models;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Ninja;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Providers;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Loot;

public class LootPricerTests
{
    private readonly ItemDefinition divineOrb = new() { Name = "Divine Orb" };
    private readonly Mock<INinjaExchangeProvider> exchange = new();
    private readonly Mock<INinjaStashProvider> stash = new();
    private readonly LootPricer pricer;

    public LootPricerTests()
    {
        var definitions = new ItemDefinitionProvider(null!, null!, null!, null!, null!, null!);
        definitions.InvariantDictionary["divine"] = divineOrb;
        exchange.Setup(x => x.GetInfo(divineOrb)).ReturnsAsync([Currency(("exalted", 400), ("chaos", 25), ("divine", 1))]);
        exchange.Setup(x => x.GetInfo(It.IsAny<Item>())).ReturnsAsync([]);
        stash.Setup(x => x.GetInfo(It.IsAny<Item>())).ReturnsAsync([]);
        pricer = new LootPricer(exchange.Object, stash.Object, definitions);
    }

    /// <summary>
    /// A currency line as Sidekick reads it from the exchange overview, worth each value in that currency.
    /// </summary>
    private static NinjaCurrency Currency(params (string Id, decimal Value)[] values) => new(
        new ApiExchangeLine { Id = "line", PrimaryValue = 1 },
        new ApiExchangeOverview
        {
            Core = new ApiExchangeCore
            {
                Items = values.Select(value => new ApiExchangeItem { Id = value.Id }).ToList(),
                Rates = values.ToDictionary(value => value.Id, value => value.Value),
            },
        })
    {
        DetailsUrl = null,
    };

    private static Item Currency()
    {
        var item = LootTestItems.ExaltedStack();
        item.InvariantDefinition = new ItemDefinition
        {
            Name = "Exalted Orb",
            NinjaExchangeItems = [new NinjaExchangeItem { DetailsId = "exalted-orb", Type = "Currency" }],
        };
        return item;
    }

    private static Item Unique()
    {
        var item = LootTestItems.Ring();
        item.InvariantDefinition = new ItemDefinition { Name = "Sapphire Ring" };
        return item;
    }

    [Fact]
    public async Task PricesCurrencyInDivinesWithTheChaosAndExaltedRatesBeside()
    {
        exchange.Setup(x => x.GetInfo(It.IsAny<Item>())).ReturnsAsync([Currency(("exalted", 1), ("divine", 0.0025m))]);

        var price = await pricer.PriceAsync(Currency());

        Assert.Equal(new LootPrice(0.0025, new LootCurrency("c", 25), new LootCurrency("ex", 400)), price);
    }

    [Fact]
    public async Task PricesOtherItemsFromTheStashOverview()
    {
        stash.Setup(x => x.GetInfo(It.IsAny<Item>())).ReturnsAsync(
        [
            new NinjaStash(new ApiStashLine { DivineValue = 0.5m }, new ApiStashOverview())
            {
                DetailsUrl = null,
                Item = new NinjaStashItem { DetailsId = "gloom-loop", Type = "UniqueAccessory" },
            },
        ]);

        var price = await pricer.PriceAsync(Unique());

        Assert.Equal(0.5, price.DivineValue);
    }

    [Fact]
    public async Task HasNoPriceWhenTheStashOverviewSaysZero()
    {
        stash.Setup(x => x.GetInfo(It.IsAny<Item>())).ReturnsAsync(
        [
            new NinjaStash(new ApiStashLine(), new ApiStashOverview())
            {
                DetailsUrl = null,
                Item = new NinjaStashItem { DetailsId = "gloom-loop", Type = "UniqueAccessory" },
            },
        ]);

        var price = await pricer.PriceAsync(Unique());

        Assert.Null(price.DivineValue);
    }

    [Fact]
    public async Task HasNoPriceWhenPoeNinjaHasNone()
    {
        var price = await pricer.PriceAsync(Unique());

        Assert.Equal(new LootPrice(null, new LootCurrency("c", 25), new LootCurrency("ex", 400)), price);
    }

    [Fact]
    public async Task HasNoExchangeRatesWithoutThePriceOfADivineOrb()
    {
        exchange.Setup(x => x.GetInfo(divineOrb)).ReturnsAsync([]);

        var price = await pricer.PriceAsync(Unique());

        Assert.Null(price.Currency);
        Assert.Null(price.Exalted);
    }
}
