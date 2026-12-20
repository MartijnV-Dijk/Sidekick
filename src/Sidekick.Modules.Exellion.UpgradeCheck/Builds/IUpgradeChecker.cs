using Sidekick.Common.Initialization;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Builds;

/// <summary>
/// Compares items against the Path of Building build set in the settings, and reloads it whenever Path of Building saves it.
/// </summary>
public interface IUpgradeChecker : IInitializableService
{
    bool HasBuildFile { get; }

    Task<UpgradeCheckResult> CompareAsync(string itemText);

    Task<UpgradeCheckResult> EquipAndCompareAsync(string itemText, string slot);

    /// <summary>
    /// Drops the items equipped since the last save and compares against the build file again.
    /// </summary>
    Task<UpgradeCheckResult> ReloadAndCompareAsync(string itemText);
}
