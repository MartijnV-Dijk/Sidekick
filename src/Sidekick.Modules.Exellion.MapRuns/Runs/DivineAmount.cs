using System.Globalization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// Loot values as Exellion writes them, so the toast and the dashboard show the same numbers as Exellion.
/// </summary>
public static class DivineAmount
{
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
