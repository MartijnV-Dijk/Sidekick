using System.Globalization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// Loot values for the toast and the dashboard: the loot's own currency, like chaos, with divines beside it.
/// </summary>
public static class DivineAmount
{
    /// <summary>
    /// Keeps a number and its unit on one line, so a narrow dashboard tile wraps only between the two amounts.
    /// </summary>
    private const char UnitSpace = '\u00a0';

    public static string Format(double divines, LootCurrency? currency)
    {
        var divineText = $"{divines.ToString("F2", CultureInfo.InvariantCulture)}{UnitSpace}div";
        if (currency == null) return divineText;

        var currencyValue = divines * currency.PerDivine;
        var format = currencyValue switch
        {
            >= 10 => "F0",
            >= 1 => "F1",
            _ => "F2",
        };
        return $"{currencyValue.ToString(format, CultureInfo.InvariantCulture)}{UnitSpace}{currency.Abbrev} · {divineText}";
    }
}
