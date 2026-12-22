using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;
using Sidekick.Common.Platform;
using Sidekick.Game;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.PriceTags.Localization;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Tags;

public sealed class PriceTagPinnerTests : IDisposable
{
    private static readonly LootCurrency Chaos = new("c", 285);

    private static readonly Item ExaltedStack = new(GameType.Poe2, new OriginalText("""
        Item Class: Stackable Currency
        Rarity: Currency
        Exalted Orb
        --------
        Stack Size: 10/20
        """))
    {
        Type = "Exalted Orb",
        Definition = new ItemDefinition { Name = "Exalted Orb" },
    };

    private readonly Mock<ILootPricer> pricer = new();
    private readonly PriceTagBoard board = new(new ManualTimeProvider(), Mock.Of<IInputProvider>(), Mock.Of<IClientLogFollower>());
    private readonly PriceTagPinner pinner;

    public PriceTagPinnerTests()
    {
        var resources = new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider().GetRequiredService<IStringLocalizer<PriceTagsResources>>();
        pinner = new PriceTagPinner(pricer.Object, board, resources);
    }

    public void Dispose() => board.Dispose();

    [Fact]
    public async Task PinsTheWholeStacksPriceWhereTheCursorWas()
    {
        pricer.Setup(x => x.PriceAsync(ExaltedStack)).ReturnsAsync(new LootPrice(0.004, Chaos));

        await pinner.PinAsync(ExaltedStack, 640, 360);

        Assert.Equal([new PriceTag(640, 360, "Exalted Orb", 0.04, "11\u00a0c")], board.Tags);
    }

    [Fact]
    public async Task PinsACheapItemInExalted()
    {
        pricer.Setup(x => x.PriceAsync(ExaltedStack)).ReturnsAsync(new LootPrice(0.0001, Chaos, new LootCurrency("ex", 3000)));

        await pinner.PinAsync(ExaltedStack, 640, 360);

        Assert.Equal("3.0\u00a0ex", Assert.Single(board.Tags).Text);
    }

    [Fact]
    public async Task PinsUnpricedItemsToo()
    {
        pricer.Setup(x => x.PriceAsync(ExaltedStack)).ReturnsAsync(new LootPrice(null, Chaos));

        await pinner.PinAsync(ExaltedStack, 640, 360);

        Assert.Equal([new PriceTag(640, 360, "Exalted Orb", null, "no price")], board.Tags);
    }

    [Fact]
    public async Task PinsNothingWhenTheCopiedTextWasNoItem()
    {
        await pinner.PinAsync(null, 640, 360);

        Assert.Empty(board.Tags);
        pricer.VerifyNoOtherCalls();
    }
}
