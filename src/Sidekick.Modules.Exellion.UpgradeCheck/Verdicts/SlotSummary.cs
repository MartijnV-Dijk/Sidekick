using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Verdicts;

public sealed record SlotSummary(
    UpgradeVerdict Verdict,
    IReadOnlyList<PobStatChange> KeyChanges,
    IReadOnlyList<PobStatChange> ResistanceDrops);
