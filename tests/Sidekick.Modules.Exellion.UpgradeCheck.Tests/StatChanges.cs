using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests;

internal static class StatChanges
{
    public static PobStatChange Change(string stat, double diff, bool better, double? percent = null, double before = 100) =>
        new(stat, stat, before, before + diff, diff, percent, better);

    public static PobSlotComparison Slot(string slot, params PobStatChange[] player) =>
        new(slot, slot, "Old ring", player, null);
}
