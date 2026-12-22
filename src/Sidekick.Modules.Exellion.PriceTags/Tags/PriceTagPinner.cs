using Microsoft.Extensions.Localization;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.PriceTags.Localization;

namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <summary>
/// Prices a copied item like loot and pins its tag, a port of Exellion's <c>usePriceTagCapture</c>. Items without a
/// price get a tag too.
/// </summary>
public sealed class PriceTagPinner(
    ILootPricer pricer,
    PriceTagBoard board,
    IStringLocalizer<PriceTagsResources> resources)
{
    /// <param name="item">Null when the copied text was not an item, which pins nothing.</param>
    /// <param name="x">Where the cursor was when the hotkey was pressed, in screen pixels.</param>
    /// <param name="y">Where the cursor was when the hotkey was pressed, in screen pixels.</param>
    public async Task PinAsync(Item? item, int x, int y)
    {
        if (item == null) return;

        var price = await pricer.PriceAsync(item);
        var loot = LootReader.FromItem(item, price, addedAt: 0);
        double? divines = loot.DivineValue == null ? null : loot.TotalDivines();
        var text = divines == null ? resources.No_Price : PriceTagText.Format(divines.Value, price);
        board.Pin(new PriceTag(x, y, loot.Name, divines, text));
    }
}
