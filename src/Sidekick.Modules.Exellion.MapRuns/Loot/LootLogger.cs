using Microsoft.Extensions.Localization;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Localization;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <summary>
/// Logs a copied item as loot of the current or last map run, a port of Exellion's loot capture. Items without a price
/// are still logged.
/// </summary>
public sealed class LootLogger(
    ILootPricer pricer,
    IClientLogFollower clientLogFollower,
    TimeProvider timeProvider,
    IStringLocalizer<MapRunsResources> resources)
{
    /// <param name="item">Null when the copied text was not an item.</param>
    /// <returns>What the toast tells the player.</returns>
    public async Task<LootToastMessage> LogAsync(Item? item)
    {
        if (item == null) return new LootToastMessage(resources.Loot_Unreadable, IsWarning: true);

        var price = await pricer.PriceAsync(item);
        var loot = LootReader.FromItem(item, price, timeProvider.GetUtcNow().ToUnixTimeMilliseconds());
        var run = await clientLogFollower.AddLootAsync(loot);
        if (run == null) return new LootToastMessage(resources.Loot_No_Run, IsWarning: true);

        var itemText = loot.StackSize > 1 ? $"{loot.Name} x{loot.StackSize}" : loot.Name;
        var value = loot.DivineValue == null ? resources.Loot_No_Price : DivineAmount.Format(loot.TotalDivines(), loot.Currency);
        return new LootToastMessage(resources.Loot_Added(itemText, MapNames.Display(run.AreaId), value), IsWarning: loot.DivineValue == null);
    }
}
