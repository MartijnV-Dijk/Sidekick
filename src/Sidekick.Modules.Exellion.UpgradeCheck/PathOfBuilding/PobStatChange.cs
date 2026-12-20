namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed record PobStatChange(
    string Stat,
    string Label,
    double Before,
    double After,
    double Diff,
    double? Percent,
    bool Better);
