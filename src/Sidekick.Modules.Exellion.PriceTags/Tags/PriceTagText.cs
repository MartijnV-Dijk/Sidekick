using System.Globalization;
using Sidekick.Modules.Exellion.MapRuns.Loot;

namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <summary>
/// One short amount, so a tag fits on the item it sits on: divines from one up, then chaos from one up, and exalted
/// below that, where chaos would round to nothing.
/// </summary>
public static class PriceTagText
{
    private const char UnitSpace = '\u00a0';

    /// <param name="divines">The amount to show, which can be a whole stack of what was priced.</param>
    /// <param name="price">Where the rates come from.</param>
    public static string Format(double divines, LootPrice price)
    {
        if (price.Currency == null || divines >= 1) return $"{divines.ToString("F2", CultureInfo.InvariantCulture)}{UnitSpace}div";

        var currency = divines * price.Currency.PerDivine >= 1 ? price.Currency : price.Exalted ?? price.Currency;
        return $"{Amount(divines * currency.PerDivine)}{UnitSpace}{currency.Abbrev}";
    }

    private static string Amount(double value) => value switch
    {
        >= 10 => value.ToString("F0", CultureInfo.InvariantCulture),
        >= 1 => value.ToString("F1", CultureInfo.InvariantCulture),
        >= 0.01 => value.ToString("F2", CultureInfo.InvariantCulture),
        _ => "<0.01",
    };
}
