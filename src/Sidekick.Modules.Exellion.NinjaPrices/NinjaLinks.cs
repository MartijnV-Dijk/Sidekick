using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Ninja;

namespace Sidekick.Modules.Exellion.NinjaPrices;

/// <summary>
/// Points item definitions at the poe.ninja entries no definition links to yet, matched on the name and base type
/// the trade site gives the item, the way Exellion looked prices up by name. Links Sidekick's data already has stay.
/// </summary>
internal static class NinjaLinks
{
    public static void Fill(List<ItemDefinition> definitions, IEnumerable<NinjaExchangeItem> exchangeItems, IEnumerable<NinjaStashItem> stashItems)
    {
        var linkedExchangeIds = definitions.SelectMany(definition => definition.NinjaExchangeItems ?? []).Select(item => item.DetailsId).ToHashSet();
        var linkedStashIds = definitions.SelectMany(definition => definition.NinjaStashItems ?? []).Select(item => item.DetailsId).ToHashSet();
        var definitionsByNameAndType = definitions
            .SelectMany(definition => (definition.TradeItems ?? []).Select(tradeItem => (Key: (tradeItem.Name ?? tradeItem.Type, tradeItem.Type), Definition: definition)))
            .Distinct()
            .ToLookup(entry => entry.Key, entry => entry.Definition);

        foreach (var exchangeItem in exchangeItems.Where(item => !linkedExchangeIds.Contains(item.DetailsId)))
        {
            foreach (var definition in definitionsByNameAndType[(exchangeItem.Name, exchangeItem.Name)])
            {
                definition.NinjaExchangeItems = [.. definition.NinjaExchangeItems ?? [], exchangeItem];
            }
        }

        foreach (var stashItem in stashItems.Where(item => !linkedStashIds.Contains(item.DetailsId)))
        {
            foreach (var definition in definitionsByNameAndType[(stashItem.Name, stashItem.BaseType)])
            {
                definition.NinjaStashItems = [.. definition.NinjaStashItems ?? [], stashItem];
            }
        }
    }
}
