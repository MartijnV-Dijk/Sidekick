using System.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Builds;

public sealed class UpgradeCheckerTests : IDisposable
{
    private const string ItemText = "Item Class: Rings";

    private static readonly PobBuildSummary Build = new("Assassin", "Monk", "Invoker", 94, "Dagger Stab", new(null, null, 1200, null, null));

    private static readonly PobItemComparison Comparison = new(new PobItemSummary("Gloom Loop", "Sapphire Ring", "RARE", "Ring"), []);

    private readonly string buildFolder = Directory.CreateTempSubdirectory("upgrade-checker-").FullName;
    private readonly Mock<ISettingsService> settings = new();
    private readonly Mock<IPobWorker> worker = new();
    private readonly UpgradeChecker checker;

    public UpgradeCheckerTests()
    {
        worker.Setup(x => x.LoadBuildAsync(It.IsAny<string>())).ReturnsAsync(Build);
        worker.Setup(x => x.CompareItemAsync(ItemText)).ReturnsAsync(Comparison);
        worker.Setup(x => x.EquipItemAsync(ItemText, It.IsAny<string>())).ReturnsAsync(Build);
        worker.Setup(x => x.StopAsync()).Returns(Task.CompletedTask);
        checker = new UpgradeChecker(settings.Object, worker.Object, NullLogger<UpgradeChecker>.Instance);
    }

    private string BuildPath => Path.Combine(buildFolder, "Assassin.xml");

    private async Task InitializeWithBuildPath(string? path)
    {
        settings.Setup(x => x.GetStringAsync(UpgradeCheckSettingKeys.PobBuildPath)).ReturnsAsync(path);
        await checker.Initialize();
    }

    [Fact]
    public async Task WithoutABuildFileTheCompareAsksForOne()
    {
        await InitializeWithBuildPath(null);

        var exception = await Assert.ThrowsAsync<UpgradeCheckException>(() => checker.CompareAsync(ItemText));

        Assert.False(checker.HasBuildFile);
        Assert.Contains("settings", exception.Message);
    }

    [Fact]
    public async Task IgnoresABuildFileOnANetworkShare()
    {
        await InitializeWithBuildPath(@"\\server\share\Assassin.xml");

        var exception = await Assert.ThrowsAsync<UpgradeCheckException>(() => checker.CompareAsync(ItemText));

        Assert.Contains("drive of this PC", exception.Message);
        worker.Verify(x => x.LoadBuildAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ComparesAgainstTheLoadedBuildAndItsSaveTime()
    {
        File.WriteAllText(BuildPath, "<PathOfBuilding2/>");
        await InitializeWithBuildPath(BuildPath);

        var result = await checker.CompareAsync(ItemText);

        Assert.Same(Comparison, result.Comparison);
        Assert.Equal("Assassin", result.Build.Name);
        Assert.Equal(File.GetLastWriteTimeUtc(BuildPath), result.Build.SavedAt.UtcDateTime);
        Assert.Empty(result.Build.EquippedSinceSave);
    }

    [Fact]
    public async Task ShowsWhyTheBuildDidNotLoad()
    {
        worker.Setup(x => x.LoadBuildAsync(It.IsAny<string>())).ThrowsAsync(new PobWorkerException("PoB could not calculate this build"));
        await InitializeWithBuildPath(BuildPath);

        var exception = await Assert.ThrowsAsync<UpgradeCheckException>(() => checker.CompareAsync(ItemText));

        Assert.Equal("PoB could not calculate this build", exception.Message);
    }

    [Fact]
    public async Task RemembersItemsEquippedSinceTheSave()
    {
        await InitializeWithBuildPath(BuildPath);

        var result = await checker.EquipAndCompareAsync(ItemText, "Ring 1");

        worker.Verify(x => x.EquipItemAsync(ItemText, "Ring 1"));
        Assert.Equal([new EquippedItem("Ring 1", "Gloom Loop")], result.Build.EquippedSinceSave);
    }

    [Fact]
    public async Task ReloadingForgetsTheEquippedItems()
    {
        await InitializeWithBuildPath(BuildPath);
        await checker.EquipAndCompareAsync(ItemText, "Ring 1");

        var result = await checker.ReloadAndCompareAsync(ItemText);

        Assert.Empty(result.Build.EquippedSinceSave);
        worker.Verify(x => x.LoadBuildAsync(BuildPath), Times.Exactly(2));
    }

    [Fact]
    public async Task LoadsTheNewBuildWhenTheSettingChanges()
    {
        await InitializeWithBuildPath(null);
        settings.Setup(x => x.GetStringAsync(UpgradeCheckSettingKeys.PobBuildPath)).ReturnsAsync(BuildPath);

        settings.Raise(x => x.OnSettingsChanged += null, (object)new[] { UpgradeCheckSettingKeys.PobBuildPath });
        var result = await checker.CompareAsync(ItemText);

        Assert.Equal("Assassin", result.Build.Name);
    }

    [Fact]
    public async Task ReloadsWhenPathOfBuildingSavesTheFile()
    {
        File.WriteAllText(BuildPath, "<PathOfBuilding2/>");
        await InitializeWithBuildPath(BuildPath);
        await checker.CompareAsync(ItemText);

        File.WriteAllText(BuildPath, "<PathOfBuilding2 saved=\"again\"/>");

        await WaitUntil(() => worker.Invocations.Count(invocation => invocation.Method.Name == nameof(IPobWorker.LoadBuildAsync)) == 2);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), "Timed out waiting for the condition");
            await Task.Delay(20);
        }
    }

    public void Dispose()
    {
        checker.Dispose();
        Directory.Delete(buildFolder, recursive: true);
    }
}
