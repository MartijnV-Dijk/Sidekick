namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed record PobBuildStats(
    double? FullDps,
    double? CombinedDps,
    double? Life,
    double? EnergyShield,
    double? TotalEhp);
