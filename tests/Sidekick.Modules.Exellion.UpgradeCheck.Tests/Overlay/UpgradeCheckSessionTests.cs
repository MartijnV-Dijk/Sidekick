using Moq;
using Sidekick.Game.ItemClasses;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Sidekick.Modules.Exellion.UpgradeCheck.Verdicts;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class UpgradeCheckSessionTests
{
    private readonly Mock<IUpgradeChecker> checker = new();
    private readonly UpgradeCheckSession session;

    public UpgradeCheckSessionTests()
    {
        checker.Setup(x => x.HasBuildFile).Returns(true);
        session = new UpgradeCheckSession(checker.Object);
    }

    internal static UpgradeCheckResult ResultWith(params PobSlotComparison[] slots) =>
        new(new PobItemComparison(new PobItemSummary("Gloom Loop", "Sapphire Ring", "RARE", "Ring"), slots),
            new PobBuildStatus("Assassin", DateTimeOffset.UtcNow, []));

    [Fact]
    public async Task WithoutABuildFileItAsksForOne()
    {
        checker.Setup(x => x.HasBuildFile).Returns(false);

        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        Assert.Equal(UpgradeCheckStatus.NoBuild, session.State.Status);
        checker.Verify(x => x.CompareAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task TheBestVerdictIsTheSlotThatGainsMost()
    {
        var result = ResultWith(Slot("Ring 1", Change("FullDPS", -50, false, -3)), Slot("Ring 2", Change("FullDPS", 50, true, 3)));
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ReturnsAsync(result);

        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        Assert.Equal(UpgradeCheckStatus.Done, session.State.Status);
        Assert.Equal(UpgradeVerdict.Upgrade, session.BestVerdict);
    }

    [Fact]
    public async Task ChecksEachPriceCheckedItemOnce()
    {
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ReturnsAsync(ResultWith());
        var item = TestItems.Of(ItemClass.Ring);

        await session.CheckAsync(item);
        await session.CheckAsync(item);

        checker.Verify(x => x.CompareAsync(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task ShowsWhyACheckFailed()
    {
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ThrowsAsync(new PobWorkerException("PoB does not recognise this item's base type"));

        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        Assert.Equal(UpgradeCheckStatus.Failed, session.State.Status);
        Assert.Equal("PoB does not recognise this item's base type", session.State.Error);
    }

    [Fact]
    public async Task EquipsTheCheckedItemInTheChosenSlot()
    {
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ReturnsAsync(ResultWith());
        checker.Setup(x => x.EquipAndCompareAsync(It.IsAny<string>(), "Ring 2")).ReturnsAsync(ResultWith());
        var item = TestItems.Of(ItemClass.Ring);
        await session.CheckAsync(item);

        await session.EquipAsync("Ring 2");

        checker.Verify(x => x.EquipAndCompareAsync(item.Text.Text, "Ring 2"));
    }

    [Fact]
    public async Task DropsTheAnswerForAnItemThatIsNoLongerShown()
    {
        var firstAnswer = new TaskCompletionSource<UpgradeCheckResult>();
        var secondResult = ResultWith(Slot("Belt", Change("FullDPS", 50, true, 3)));
        checker.SetupSequence(x => x.CompareAsync(It.IsAny<string>()))
            .Returns(firstAnswer.Task)
            .ReturnsAsync(secondResult);

        var firstCheck = session.CheckAsync(TestItems.Of(ItemClass.Ring));
        await session.CheckAsync(TestItems.Of(ItemClass.Belt));
        firstAnswer.SetResult(ResultWith());
        await firstCheck;

        Assert.Same(secondResult, session.State.Result);
    }
}
