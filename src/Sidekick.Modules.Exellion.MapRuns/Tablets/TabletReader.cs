using System.Text.RegularExpressions;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Sidekick.Modules.Exellion.MapRuns.Items;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Tablets;

/// <summary>
/// Turns a price checked item into the tablet a run records.
/// </summary>
public static partial class TabletReader
{
    /// <returns>Null for anything but a tablet with uses left.</returns>
    public static CheckedTablet? FromItem(Item item)
    {
        if (item.ItemClass?.Type != ItemClass.Tablet) return null;
        if ((item.TradeItem?.Type ?? item.Type) is not { } type) return null;
        if (ItemReading.ReadLineNumber(item, UsesRemainingLine()) is not ({ } usesRemaining and > 0)) return null;

        var tablet = new Tablet
        {
            Name = item.Name,
            Type = type,
            Rarity = item.Properties.Rarity.ToString(),
            Modifiers = item.Stats.Where(stat => stat.Category != StatCategory.Pseudo).Select(ItemReading.Modifier).ToList(),
        };
        return new CheckedTablet(tablet, usesRemaining);
    }

    /// <summary>
    /// Sidekick turns this line into a pseudo stat, which is why pseudo stats are left out of the modifiers. The
    /// number comes from the English item text, like a waystone's monster level.
    /// </summary>
    [GeneratedRegex("^([0-9]+) uses? remaining")]
    private static partial Regex UsesRemainingLine();
}
