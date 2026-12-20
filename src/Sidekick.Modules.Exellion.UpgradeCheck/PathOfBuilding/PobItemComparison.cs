namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed record PobItemComparison(PobItemSummary Item, IReadOnlyList<PobSlotComparison> Slots);
