using System.Globalization;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <summary>
/// One short amount, so a tag fits on the item it sits on: divines from one up, the loot's own currency below that,
/// like Exellion's <c>formatDivines</c>.
/// </summary>
public static class PriceTagText
{
    private const char UnitSpace = '\u00a0';

    public static string Format(double divines, LootCurrency? currency)
    {
        if (currency == null || divines >= 1) return $"{divines.ToString("F2", CultureInfo.InvariantCulture)}{UnitSpace}div";

        var currencyValue = divines * currency.PerDivine;
        return $"{currencyValue.ToString(currencyValue >= 10 ? "F0" : "F1", CultureInfo.InvariantCulture)}{UnitSpace}{currency.Abbrev}";
    }
}
