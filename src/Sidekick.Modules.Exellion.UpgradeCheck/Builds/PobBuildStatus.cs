namespace Sidekick.Modules.Exellion.UpgradeCheck.Builds;

/// <summary>
/// Which build a comparison used, so the player can tell when the build file is older than their gear.
/// </summary>
public sealed record PobBuildStatus(string Name, DateTimeOffset SavedAt, IReadOnlyList<EquippedItem> EquippedSinceSave);
