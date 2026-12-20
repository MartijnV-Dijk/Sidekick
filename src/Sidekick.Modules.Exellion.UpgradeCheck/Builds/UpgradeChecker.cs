using Microsoft.Extensions.Logging;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Builds;

public sealed class UpgradeChecker(
    ISettingsService settingsService,
    IPobWorker worker,
    ILogger<UpgradeChecker> logger) : IUpgradeChecker, IDisposable
{
    private const string NoBuildMessage = "No Path of Building build loaded, check the build file in the upgrade check settings";

    /// <summary>
    /// Path of Building writes the file in more than one step, so the reload waits for it to settle.
    /// </summary>
    private static readonly TimeSpan ReloadDelay = TimeSpan.FromMilliseconds(500);

    private string? buildPath;
    private PobBuildStatus? buildStatus;
    private string? loadError;
    private Task loading = Task.CompletedTask;
    private FileSystemWatcher? buildWatcher;
    private CancellationTokenSource? pendingReload;

    public bool HasBuildFile => !string.IsNullOrWhiteSpace(buildPath);

    /// <summary>
    /// Doesn't wait for the build to load, so starting Path of Building never holds up Sidekick's startup. A comparison
    /// waits for it instead.
    /// </summary>
    public async Task Initialize()
    {
        settingsService.OnSettingsChanged -= OnSettingsChanged;
        settingsService.OnSettingsChanged += OnSettingsChanged;
        UseBuild(await settingsService.GetStringAsync(UpgradeCheckSettingKeys.PobBuildPath));
    }

    public async Task<UpgradeCheckResult> CompareAsync(string itemText)
    {
        var build = await RequireBuildAsync();
        var comparison = await worker.CompareItemAsync(itemText);
        return new UpgradeCheckResult(comparison, build);
    }

    public async Task<UpgradeCheckResult> EquipAndCompareAsync(string itemText, string slot)
    {
        var build = await RequireBuildAsync();
        await worker.EquipItemAsync(itemText, slot);
        var comparison = await worker.CompareItemAsync(itemText);
        buildStatus = build with
        {
            EquippedSinceSave = [.. build.EquippedSinceSave, new EquippedItem(slot, comparison.Item.Name)],
        };
        return new UpgradeCheckResult(comparison, buildStatus);
    }

    public async Task<UpgradeCheckResult> ReloadAndCompareAsync(string itemText)
    {
        loading = ReloadAsync();
        return await CompareAsync(itemText);
    }

    private async Task<PobBuildStatus> RequireBuildAsync()
    {
        await loading;
        return buildStatus ?? throw new UpgradeCheckException(loadError ?? NoBuildMessage);
    }

    private async void OnSettingsChanged(string[] keys)
    {
        if (!keys.Contains(UpgradeCheckSettingKeys.PobBuildPath)) return;

        UseBuild(await settingsService.GetStringAsync(UpgradeCheckSettingKeys.PobBuildPath));
    }

    private void UseBuild(string? path)
    {
        if (path == buildPath) return;

        buildPath = path;
        buildStatus = null;
        loadError = null;
        StopWatching();

        if (string.IsNullOrWhiteSpace(path))
        {
            loading = worker.StopAsync();
            return;
        }

        if (!BuildFilePath.IsLocalXml(path))
        {
            loadError = "The build file must be a .xml file on a drive of this PC";
            logger.LogWarning("[UpgradeCheck] Ignored build path {Path}: it is not a local .xml file.", path);
            loading = worker.StopAsync();
            return;
        }

        WatchBuildFile(path);
        loading = ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        var path = buildPath;
        if (path == null) return;

        try
        {
            var savedAt = new DateTimeOffset(File.GetLastWriteTimeUtc(path));
            var build = await worker.LoadBuildAsync(path);
            if (path != buildPath) return;

            buildStatus = new PobBuildStatus(build.Name, savedAt, []);
            loadError = null;
            logger.LogInformation("[UpgradeCheck] Loaded {Name}: level {Level} {Class}, main skill {Skill}.",
                                  build.Name,
                                  build.Level,
                                  build.Ascendancy ?? build.ClassName,
                                  build.MainSkill ?? "none");
        }
        catch (Exception exception) when (exception is PobWorkerException or IOException or UnauthorizedAccessException)
        {
            if (path != buildPath) return;

            buildStatus = null;
            loadError = exception.Message;
            logger.LogError("[UpgradeCheck] Could not load {Path}: {Message}", path, exception.Message);
        }
    }

    private void WatchBuildFile(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (directory == null || !Directory.Exists(directory)) return;

        buildWatcher = new FileSystemWatcher(directory, Path.GetFileName(path))
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size,
        };
        buildWatcher.Changed += ScheduleReload;
        buildWatcher.Created += ScheduleReload;
        buildWatcher.Renamed += ScheduleReload;
        buildWatcher.EnableRaisingEvents = true;
    }

    private void ScheduleReload(object sender, FileSystemEventArgs change)
    {
        pendingReload?.Cancel();
        pendingReload = new CancellationTokenSource();
        _ = ReloadAfterDelayAsync(pendingReload.Token);
    }

    private async Task ReloadAfterDelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(ReloadDelay, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        loading = ReloadAsync();
        await loading;
    }

    private void StopWatching()
    {
        pendingReload?.Cancel();
        buildWatcher?.Dispose();
        buildWatcher = null;
    }

    public void Dispose()
    {
        settingsService.OnSettingsChanged -= OnSettingsChanged;
        StopWatching();
    }
}
