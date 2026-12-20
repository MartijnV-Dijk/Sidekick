namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed record PobSlotComparison(
    string Slot,
    string Label,
    string? Replacing,
    IReadOnlyList<PobStatChange> Player,
    IReadOnlyList<PobStatChange>? Minion);
