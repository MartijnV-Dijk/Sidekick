namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed record PobBuildSummary(
    string Name,
    string ClassName,
    string? Ascendancy,
    int Level,
    string? MainSkill,
    PobBuildStats Stats);
