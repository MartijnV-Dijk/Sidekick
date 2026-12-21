using Sidekick.Common.Exceptions;
using Sidekick.Game.Parser;
using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.MapRuns.Items;

public static class CopiedItems
{
    /// <param name="text">What the game copied, or null when the copy failed.</param>
    /// <returns>Null when the text is not an item.</returns>
    public static Item? TryParseCopied(this ItemParser itemParser, string? text)
    {
        if (string.IsNullOrEmpty(text)) return null;

        try
        {
            return itemParser.ParseItem(text);
        }
        catch (UnparsableException)
        {
            return null;
        }
    }
}
