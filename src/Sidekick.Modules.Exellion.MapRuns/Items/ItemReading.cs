using System.Globalization;
using System.Text.RegularExpressions;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Items;

/// <summary>
/// What waystones and tablets read from a price checked item the same way.
/// </summary>
internal static class ItemReading
{
    /// <summary>
    /// Sidekick keeps the number the game shows negative when its stat text says "less" or "reduced", while Exellion
    /// stores it as shown.
    /// </summary>
    public static WaystoneModifier Modifier(Stat stat)
    {
        var definition = stat.Definitions[0];
        if (!definition.Text.Contains('#') || stat.Values.Count == 0) return new WaystoneModifier(definition.Text, null);

        var shownRoll = definition.Negate ? -stat.AverageValue : stat.AverageValue;
        return new WaystoneModifier(definition.Text, shownRoll);
    }

    /// <returns>The number <paramref name="line"/> captures from the first item text line it matches.</returns>
    public static int? ReadLineNumber(Item item, Regex line)
    {
        var match = item.Text.Blocks
            .SelectMany(block => block.Lines)
            .Select(itemLine => line.Match(itemLine.Text))
            .FirstOrDefault(lineMatch => lineMatch.Success);
        return match == null ? null : int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }
}
