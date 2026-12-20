using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Game.ItemClasses;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class UpgradeResultTests
{
    private readonly Mock<IUpgradeChecker> checker = new();

    private ComponentTestContext CreateContext(out UpgradeCheckSession session)
    {
        checker.Setup(x => x.HasBuildFile).Returns(true);
        session = new UpgradeCheckSession(checker.Object);
        var context = new ComponentTestContext();
        context.Services.AddSingleton(session);
        return context;
    }

    [Fact]
    public async Task AsksForABuildFileWhenNoneIsSet()
    {
        using var context = CreateContext(out var session);
        checker.Setup(x => x.HasBuildFile).Returns(false);
        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        var result = context.RenderComponent<UpgradeResult>();

        Assert.Contains("Set your Path of Building build file", result.Markup);
    }

    [Fact]
    public async Task ShowsEverySlotOfTheComparison()
    {
        using var context = CreateContext(out var session);
        checker.Setup(x => x.CompareAsync(It.IsAny<string>()))
            .ReturnsAsync(UpgradeCheckSessionTests.ResultWith(Slot("Ring 1", Change("FullDPS", 5, true, 1)), Slot("Ring 2", Change("FullDPS", -5, false, -1))));
        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        var result = context.RenderComponent<UpgradeResult>();

        Assert.Contains("Compared with Assassin", result.Markup);
        Assert.Equal(["Upgrade", "Downgrade"], result.QueryAll("span.rounded").Select(verdict => verdict.ReadableText()));
    }

    [Fact]
    public async Task SaysSoWhenTheBuildHasNoSlotForTheItem()
    {
        using var context = CreateContext(out var session);
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ReturnsAsync(UpgradeCheckSessionTests.ResultWith());
        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        var result = context.RenderComponent<UpgradeResult>();

        Assert.Contains("Your build has no slot for this item.", result.Markup);
    }

    [Fact]
    public async Task ShowsTheErrorOfAFailedCheck()
    {
        using var context = CreateContext(out var session);
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).ThrowsAsync(new UpgradeCheckException("Path of Building stopped"));
        await session.CheckAsync(TestItems.Of(ItemClass.Ring));

        var result = context.RenderComponent<UpgradeResult>();

        Assert.Contains("Path of Building stopped", result.Markup);
    }

    [Fact]
    public async Task UpdatesWhenTheSessionFinishesACheck()
    {
        using var context = CreateContext(out var session);
        var answer = new TaskCompletionSource<UpgradeCheckResult>();
        checker.Setup(x => x.CompareAsync(It.IsAny<string>())).Returns(answer.Task);
        var check = session.CheckAsync(TestItems.Of(ItemClass.Ring));
        var result = context.RenderComponent<UpgradeResult>();
        Assert.Contains("Checking against your build", result.Markup);

        answer.SetResult(UpgradeCheckSessionTests.ResultWith(Slot("Ring 1", Change("FullDPS", 5, true, 1))));
        await check;

        result.WaitForAssertion(() => Assert.Contains("Upgrade", result.Query("span.rounded").ReadableText()));
    }
}
