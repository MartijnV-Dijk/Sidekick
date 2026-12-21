using System.Globalization;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <summary>
/// Turns a copied item into loot, a port of Exellion's <c>lootItemFrom</c>.
/// </summary>
public static class LootReader
{
    /// <summary>
    /// Sidekick's parser skips the stack size. Only the English label is known, so a client in another language logs
    /// every stack as one item.
    /// </summary>
    private const string StackSizeLabel = "Stack Size: ";

    /// <param name="addedAt">Unix milliseconds.</param>
    public static LootItem FromItem(Item item, LootPrice price, long addedAt) => new(
        item.Definition?.Name ?? item.Type ?? item.Name ?? "",
        StackSize(item),
        price.DivineValue,
        price.Currency,
        addedAt);

    /// <summary>
    /// Reads "Stack Size: 2,448/40" as 2448: the separator between thousands depends on the client.
    /// </summary>
    private static int StackSize(Item item)
    {
        var line = item.Text.Text.Split('\n').Select(textLine => textLine.Trim()).FirstOrDefault(textLine => textLine.StartsWith(StackSizeLabel, StringComparison.Ordinal));
        if (line == null) return 1;

        var digits = new string(line[StackSizeLabel.Length..].TakeWhile(character => character != '/').Where(char.IsAsciiDigit).ToArray());
        return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var stackSize) && stackSize > 0 ? stackSize : 1;
    }
}
