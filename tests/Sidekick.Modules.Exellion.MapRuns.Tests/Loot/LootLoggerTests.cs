using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Localization;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Loot;

public class LootLoggerTests
{
    private static readonly LootCurrency Exalted = new("ex", 100);

    private static readonly MapRun SwampTower = new()
    {
        Id = "2220311282-1766404800000",
        AreaId = "MapSwampTower",
        StartedAt = 1766404800000,
        ActiveMs = 0,
        SideAreas = [],
        Finished = false,
    };

    private readonly Mock<ILootPricer> pricer = new();
    private readonly Mock<IClientLogFollower> follower = new(MockBehavior.Strict);
    private readonly ManualTimeProvider clock = new();
    private readonly LootLogger logger;

    public LootLoggerTests()
    {
        pricer.Setup(x => x.PriceAsync(It.IsAny<Item>())).ReturnsAsync(new LootPrice(0.01, Exalted));
        follower.Setup(x => x.AddLootAsync(It.IsAny<LootItem>())).ReturnsAsync(SwampTower);
        var resources = new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider().GetRequiredService<IStringLocalizer<MapRunsResources>>();
        logger = new LootLogger(pricer.Object, follower.Object, clock, resources);
    }

    [Fact]
    public async Task AddsTheHoveredStackWithItsPriceToTheCurrentRun()
    {
        var message = await logger.LogAsync(LootTestItems.ExaltedStack());

        var expectedLoot = new LootItem("Exalted Orb", 12, 0.01, Exalted, clock.GetUtcNow().ToUnixTimeMilliseconds());
        follower.Verify(x => x.AddLootAsync(expectedLoot));
        Assert.Equal(new LootToastMessage("Exalted Orb x12 added to Swamp Tower: 12\u00a0ex · 0.12\u00a0div", IsWarning: false), message);
    }

    [Fact]
    public async Task StillAddsItemsWithoutAPriceAndSaysSo()
    {
        pricer.Setup(x => x.PriceAsync(It.IsAny<Item>())).ReturnsAsync(new LootPrice(null, Exalted));

        var message = await logger.LogAsync(LootTestItems.ExaltedStack());

        follower.Verify(x => x.AddLootAsync(It.IsAny<LootItem>()));
        Assert.Equal(new LootToastMessage("Exalted Orb x12 added to Swamp Tower: no price found", IsWarning: true), message);
    }

    [Fact]
    public async Task LeavesOutTheStackSizeOfASingleItem()
    {
        var message = await logger.LogAsync(LootTestItems.Ring());

        Assert.StartsWith("Sapphire Ring added to Swamp Tower", message.Text);
    }

    [Fact]
    public async Task WarnsWhenThereIsNoMapRunToAddTo()
    {
        follower.Setup(x => x.AddLootAsync(It.IsAny<LootItem>())).ReturnsAsync((MapRun?)null);

        var message = await logger.LogAsync(LootTestItems.ExaltedStack());

        Assert.Equal(new LootToastMessage("No map run yet to add this to. Enter a map first.", IsWarning: true), message);
    }

    [Fact]
    public async Task WarnsWhenTheCopiedTextIsNotAnItem()
    {
        var message = await logger.LogAsync(null);

        follower.Verify(x => x.AddLootAsync(It.IsAny<LootItem>()), Times.Never);
        Assert.Equal(new LootToastMessage("Could not read this item.", IsWarning: true), message);
    }

    [Fact]
    public async Task DoesNotKeepALoggedWaystoneForTheNextMap()
    {
        await logger.LogAsync(TestItems.RareMap());

        follower.Verify(x => x.RememberCheckedWaystone(It.IsAny<Waystone>()), Times.Never);
    }
}
