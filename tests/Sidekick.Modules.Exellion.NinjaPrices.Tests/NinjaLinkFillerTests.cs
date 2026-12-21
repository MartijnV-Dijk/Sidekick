using Moq;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Ninja;
using Sidekick.Game.Providers;
using Xunit;

namespace Sidekick.Modules.Exellion.NinjaPrices.Tests;

public class NinjaLinkFillerTests
{
    private readonly Mock<ISettingsService> settings = new();
    private readonly NinjaProvider ninjaProvider = new(null!, null!, null!);
    private readonly ItemDefinitionProvider definitions = new(null!, null!, null!, null!, null!, null!);
    private readonly ItemDefinition bloodvial = new()
    {
        Name = "Bloodvial of Eldra",
        TradeItems = [new TradeItem { Type = "Bloodvial of Eldra" }],
    };
    private readonly NinjaLinkFiller filler;

    public NinjaLinkFillerTests()
    {
        definitions.InvariantDefinitions.Add(bloodvial);
        settings.Setup(x => x.GetGameAsync()).ReturnsAsync(GameType.Poe2);
        filler = new NinjaLinkFiller(settings.Object, ninjaProvider, definitions);
    }

    [Fact]
    public async Task LinksForgemarksFromExellionsOwnList()
    {
        await filler.Initialize();

        var link = Assert.Single(bloodvial.NinjaExchangeItems!);
        Assert.Equal(("Forgemarks", "forgemarks-and-bloodmarks", "bloodvial-of-eldra"), (link.Type, link.Url, link.TradeId));
    }

    [Fact]
    public async Task UsesSidekicksEntryOnceItsDataHasOne()
    {
        var sidekicksEntry = new NinjaExchangeItem { DetailsId = "bloodvial-of-eldra", Type = "Forgemarks", Name = "Bloodvial of Eldra", TradeId = "sidekicks-id" };
        ninjaProvider.ExchangeItems["bloodvial-of-eldra"] = [sidekicksEntry];

        await filler.Initialize();

        Assert.Equal([sidekicksEntry], bloodvial.NinjaExchangeItems);
    }

    [Fact]
    public async Task LeavesPathOfExile1Alone()
    {
        settings.Setup(x => x.GetGameAsync()).ReturnsAsync(GameType.Poe1);

        await filler.Initialize();

        Assert.Null(bloodvial.NinjaExchangeItems);
    }
}
