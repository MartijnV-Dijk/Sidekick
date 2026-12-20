namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

/// <summary>
/// Path of Building running headless, see pob/README.md for the protocol.
/// </summary>
public interface IPobWorker
{
    Task<PobBuildSummary> LoadBuildAsync(string buildPath);

    Task<PobItemComparison> CompareItemAsync(string itemText);

    /// <summary>
    /// Changes only the worker's copy of the build, never the build file.
    /// </summary>
    Task<PobBuildSummary> EquipItemAsync(string itemText, string slot);

    Task StopAsync();
}
