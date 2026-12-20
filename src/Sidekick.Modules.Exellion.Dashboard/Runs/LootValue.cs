using System.Globalization;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Runs;

/// <summary>
/// Loot values in divine orbs, worked out the way Exellion's dashboard does, so both show the same numbers.
/// </summary>
public static class LootValue
{
    private const double HourMs = 3_600_000;

    public static double Divines(LootItem loot) => (loot.DivineValue ?? 0) * loot.StackSize;

    public static double RunDivines(DashboardRun run) => run.Loot.Sum(Divines);

    /// <summary>
    /// The exchange rate logged most recently, which is the closest to today's.
    /// </summary>
    public static LootCurrency? LatestCurrency(IEnumerable<DashboardRun> runs) => runs
        .SelectMany(run => run.Loot)
        .Where(loot => loot.Currency != null)
        .MaxBy(loot => loot.AddedAt)
        ?.Currency;

    /// <summary>
    /// Only counts the map time of runs with logged loot, so maps run without logging loot don't pull the rate down.
    /// </summary>
    /// <returns>Null when no loot was logged.</returns>
    public static double? DivinesPerHour(IEnumerable<DashboardRun> runs)
    {
        var runsWithLoot = runs.Where(run => run.Loot.Count > 0).ToList();
        var activeMs = runsWithLoot.Sum(run => run.Run.ActiveMs);
        if (activeMs == 0) return null;

        return runsWithLoot.Sum(RunDivines) / activeMs * HourMs;
    }

    /// <summary>
    /// Values under a divine read better in the smaller currency, like 12 ex rather than 0.03 div.
    /// </summary>
    public static string Format(double divines, LootCurrency? currency)
    {
        if (currency == null || divines >= 1) return $"{divines.ToString("F2", CultureInfo.InvariantCulture)} div";

        var currencyValue = divines * currency.PerDivine;
        var format = currencyValue >= 10 ? "F0" : "F1";
        return $"{currencyValue.ToString(format, CultureInfo.InvariantCulture)} {currency.Abbrev}";
    }
}
