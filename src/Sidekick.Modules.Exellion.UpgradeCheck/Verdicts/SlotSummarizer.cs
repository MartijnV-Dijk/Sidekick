using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Verdicts;

/// <summary>
/// Turns Path of Building's long list of stat changes into a verdict from damage and effective HP, the way a player reads
/// the comparison.
/// </summary>
public static class SlotSummarizer
{
    /// <summary>
    /// Path of Building shows a different damage stat depending on the skill, and only lists stats that changed. The
    /// first one present is the most complete measure of damage for the build.
    /// </summary>
    private static readonly string[] DamageStatsByPriority =
    [
        "FullDPS",
        "CombinedDPS",
        "CombinedAvg",
        "WithImpaleDPS",
        "WithIgniteDPS",
        "WithPoisonDPS",
        "WithBleedDPS",
        "WithDotDPS",
        "TotalDPS",
        "AverageDamage",
    ];

    private const string SurvivalStat = "TotalEHP";

    private static readonly HashSet<string> PoolStats = ["Life", "EnergyShield"];

    private static readonly HashSet<string> ResistanceStats = ["FireResist", "ColdResist", "LightningResist", "ChaosResist"];

    /// <summary>
    /// Changes smaller than this, in percent, are noise from rounding and conditional effects.
    /// </summary>
    private const double MeaningfulPercent = 0.5;

    public static SlotSummary Summarize(PobSlotComparison comparison)
    {
        var damage = FirstPresent(comparison.Minion ?? comparison.Player, DamageStatsByPriority);
        var survival = FirstPresent(comparison.Player, [SurvivalStat]);
        var pools = comparison.Player.Where(change => PoolStats.Contains(change.Stat));
        int[] directions = [Direction(damage), Direction(survival)];

        return new SlotSummary(
            VerdictFor(hasGains: directions.Contains(1), hasLosses: directions.Contains(-1)),
            new[] { damage, survival }.OfType<PobStatChange>().Concat(pools).ToList(),
            comparison.Player.Where(change => ResistanceStats.Contains(change.Stat) && change.Diff < 0).ToList());
    }

    private static PobStatChange? FirstPresent(IEnumerable<PobStatChange> changes, IEnumerable<string> statsByPriority)
    {
        var changesByStat = changes.ToLookup(change => change.Stat);
        return statsByPriority.Select(stat => changesByStat[stat].FirstOrDefault()).FirstOrDefault(change => change != null);
    }

    private static int Direction(PobStatChange? change)
    {
        if (change == null) return 0;
        if (change.Percent is { } percent && Math.Abs(percent) < MeaningfulPercent) return 0;
        return change.Better ? 1 : -1;
    }

    private static UpgradeVerdict VerdictFor(bool hasGains, bool hasLosses) => (hasGains, hasLosses) switch
    {
        (true, true) => UpgradeVerdict.TradeOff,
        (true, false) => UpgradeVerdict.Upgrade,
        (false, true) => UpgradeVerdict.Downgrade,
        _ => UpgradeVerdict.NoChange,
    };
}
