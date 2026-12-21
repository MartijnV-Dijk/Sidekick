using Microsoft.Extensions.Logging;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.MapRuns.Tablets;

namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

/// <summary>
/// Follows Client.txt and records the map runs in it. Only reads the file: it starts at the end, like Exellion, so
/// past runs come in only through an import.
/// </summary>
public sealed class ClientLogFollower(
    IProcessProvider processProvider,
    ISettingsService settingsService,
    MapRunStore store,
    TimeProvider timeProvider,
    ILogger<ClientLogFollower> logger) : IClientLogFollower, IDisposable
{
    private const int ChunkSize = 64 * 1024;

    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(450);

    /// <summary>
    /// Asking for the game's log path lists every running process, too slow to do on every poll.
    /// </summary>
    private static readonly TimeSpan GameLookupInterval = TimeSpan.FromSeconds(15);

    private readonly SemaphoreSlim reading = new(1, 1);
    private readonly CancellationTokenSource stopping = new();
    private readonly ClientLogParser parser = new(TimeZoneInfo.Local);
    private readonly RunRecorder recorder = new();
    private LogLineSplitter splitter = new();
    private Task? following;
    private string? logPath;
    private long? lastGameLookup;
    private long offset;

    public string? FollowedPath { get; private set; }

    public event Action? AreaEntered;

    public Task Initialize()
    {
        following ??= FollowAsync(stopping.Token);
        return Task.CompletedTask;
    }

    public Task<ClientLogImport?> ImportAsync() => Task.Run(async () =>
    {
        await reading.WaitAsync();
        try
        {
            var path = await FindLogAsync();
            if (path == null) return null;

            Follow(path, fromOffset: 0);
            var runCount = await ReadToEndAsync(stopping.Token);
            return new ClientLogImport(path, runCount);
        }
        finally
        {
            reading.Release();
        }
    });

    public void RememberCheckedWaystone(Waystone waystone) =>
        recorder.RememberCheckedWaystone(waystone, timeProvider.GetUtcNow().ToUnixTimeMilliseconds());

    public void RememberCheckedTablet(CheckedTablet checkedTablet) =>
        recorder.RememberCheckedTablet(checkedTablet, timeProvider.GetUtcNow().ToUnixTimeMilliseconds());

    public async Task<MapRun?> AddLootAsync(LootItem loot)
    {
        await reading.WaitAsync();
        try
        {
            var run = recorder.AddLoot(loot);
            if (run != null) store.Record([run]);
            return run;
        }
        finally
        {
            reading.Release();
        }
    }

    internal async Task ReadNewLinesAsync(CancellationToken cancellationToken)
    {
        await reading.WaitAsync(cancellationToken);
        try
        {
            var path = await FindLogAsync();
            if (path == null) return;

            if (path != FollowedPath) Follow(path, new FileInfo(path).Length);
            await ReadToEndAsync(cancellationToken);
        }
        finally
        {
            reading.Release();
        }
    }

    private async Task FollowAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                try
                {
                    await ReadNewLinesAsync(cancellationToken);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    logger.LogWarning(exception, "[MapRuns] Could not read {Path}", FollowedPath);
                }

                await Task.Delay(PollInterval, timeProvider, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    /// <summary>
    /// The running game knows where its log is. With the game closed, the last path it gave still works, which lets
    /// an import run before the game starts.
    /// </summary>
    private async Task<string?> FindLogAsync()
    {
        logPath ??= await settingsService.GetStringAsync(MapRunSettingKeys.ClientLogPath);

        if (lastGameLookup == null || timeProvider.GetElapsedTime(lastGameLookup.Value) >= GameLookupInterval)
        {
            lastGameLookup = timeProvider.GetTimestamp();
            var gamePath = processProvider.ClientLogPath;
            if (gamePath != null && gamePath != logPath)
            {
                logPath = gamePath;
                await settingsService.SetAsync(MapRunSettingKeys.ClientLogPath, gamePath);
            }
        }

        return logPath != null && File.Exists(logPath) ? logPath : null;
    }

    private void Follow(string path, long fromOffset)
    {
        FollowedPath = path;
        offset = fromOffset;
        splitter = new LogLineSplitter();
    }

    /// <returns>How many runs the new lines changed.</returns>
    private async Task<int> ReadToEndAsync(CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            FollowedPath!,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete,
            ChunkSize,
            useAsync: true);

        if (stream.Length < offset) Follow(FollowedPath!, fromOffset: 0);
        if (stream.Length == offset) return 0;

        stream.Position = offset;
        var isPathOfExile2 = await settingsService.GetGameAsync() == GameType.Poe2;
        var changedRuns = new Dictionary<string, MapRun>();
        var enteredArea = false;
        var buffer = new byte[ChunkSize];
        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            offset += bytesRead;
            if (!isPathOfExile2) continue;

            foreach (var line in splitter.Push(buffer.AsSpan(0, bytesRead)))
            {
                var logEvent = parser.Parse(line);
                if (logEvent == null) continue;

                enteredArea |= logEvent is ZoneLoaded;

                foreach (var run in recorder.Handle(logEvent))
                {
                    changedRuns[run.Id] = run;
                }
            }
        }

        store.Record(changedRuns.Values);
        if (enteredArea) AreaEntered?.Invoke();
        return changedRuns.Count;
    }

    public void Dispose()
    {
        stopping.Cancel();
        stopping.Dispose();
        reading.Dispose();
    }
}
