using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.ClientLog;

public sealed class ClientLogFollowerTests : IDisposable
{
    private const string FirstMap = """
        2026/12/20 01:16:08 655234750 2caa05ff [DEBUG Client 1308] Generating level 80 area "MapChannel" with seed 4292206200
        2026/12/20 01:22:42 655628875 2caa05ff [DEBUG Client 1308] Generating level 65 area "HideoutLimestone" with seed 1

        """;

    private const string SecondMap = """
        2026/12/20 01:23:14 655660609 2caa05ff [DEBUG Client 1308] Generating level 80 area "MapExcavation" with seed 3151129461
        2026/12/20 01:24:43 655749531 2caa05ff [DEBUG Client 1308] Generating level 65 area "HideoutLimestone" with seed 1

        """;

    private readonly TemporaryFolder folder = new();
    private readonly string logPath;
    private readonly string historyPath;
    private readonly Mock<IProcessProvider> processProvider = new();
    private readonly Mock<ISettingsService> settings = new();
    private readonly ClientLogFollower follower;

    public ClientLogFollowerTests()
    {
        logPath = folder.File("Client.txt");
        historyPath = folder.File("map-runs.ndjson");
        File.WriteAllText(logPath, FirstMap);
        processProvider.Setup(x => x.ClientLogPath).Returns(logPath);
        settings.Setup(x => x.GetGameAsync()).ReturnsAsync(GameType.Poe2);
        follower = new ClientLogFollower(
            processProvider.Object,
            settings.Object,
            new MapRunStore(historyPath, NullLogger<MapRunStore>.Instance),
            TimeProvider.System,
            NullLogger<ClientLogFollower>.Instance);
    }

    public void Dispose()
    {
        follower.Dispose();
        folder.Dispose();
    }

    private string[] RecordedAreas() =>
        File.Exists(historyPath)
            ? File.ReadAllLines(historyPath).Select(line => line.Split("\"areaId\":\"")[1].Split('"')[0]).Distinct().ToArray()
            : [];

    [Fact]
    public async Task RecordsOnlyWhatTheGameWritesAfterItStarts()
    {
        await follower.ReadNewLinesAsync(CancellationToken.None);
        File.AppendAllText(logPath, SecondMap);

        await follower.ReadNewLinesAsync(CancellationToken.None);

        Assert.Equal(["MapExcavation"], RecordedAreas());
        Assert.Equal(logPath, follower.FollowedPath);
    }

    [Fact]
    public async Task ImportsEveryRunAlreadyInTheLog()
    {
        File.AppendAllText(logPath, SecondMap);

        var import = await follower.ImportAsync();

        Assert.Equal(new ClientLogImport(logPath, 2), import);
        Assert.Equal(["MapChannel", "MapExcavation"], RecordedAreas());
    }

    [Fact]
    public async Task RemembersWhereTheGameKeepsItsLog()
    {
        await follower.ReadNewLinesAsync(CancellationToken.None);

        settings.Verify(x => x.SetAsync(MapRunSettingKeys.ClientLogPath, logPath));
    }

    [Fact]
    public async Task ImportsFromTheRememberedLogWhileTheGameIsClosed()
    {
        processProvider.Setup(x => x.ClientLogPath).Returns((string?)null);
        settings.Setup(x => x.GetStringAsync(MapRunSettingKeys.ClientLogPath)).ReturnsAsync(logPath);

        var import = await follower.ImportAsync();

        Assert.Equal(1, import?.RunCount);
    }

    [Fact]
    public async Task HasNothingToImportBeforeTheGameWasSeen()
    {
        processProvider.Setup(x => x.ClientLogPath).Returns((string?)null);

        Assert.Null(await follower.ImportAsync());
    }

    [Fact]
    public async Task LeavesPathOfExile1LogsOut()
    {
        settings.Setup(x => x.GetGameAsync()).ReturnsAsync(GameType.Poe1);

        var import = await follower.ImportAsync();

        Assert.Equal(0, import?.RunCount);
        Assert.Empty(RecordedAreas());
    }
}
