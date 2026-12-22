using Sidekick.Apis.PoeNinja.Exchange;
using Sidekick.Apis.PoeNinja.Stash;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Providers;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <summary>
/// Prices loot with Sidekick's poe.ninja providers, which keep each overview for an hour. Currency trades on the
/// exchange, everything else comes from the stash overviews, the way Sidekick's price check reads them.
/// </summary>
public sealed class LootPricer(
    INinjaExchangeProvider exchangeProvider,
    INinjaStashProvider stashProvider,
    ItemDefinitionProvider itemDefinitionProvider) : ILootPricer
{
    private const string DivineId = "divine";
    private const string ChaosId = "chaos";
    private const string ExaltedId = "exalted";

    /// <summary>
    /// The abbreviation Exellion writes when its core currency is set to chaos, so Exellion reads the loot back unchanged.
    /// </summary>
    private const string ChaosAbbrev = "c";

    private const string ExaltedAbbrev = "ex";

    public async Task<LootPrice> PriceAsync(Item item)
    {
        var divineValue = item.InvariantDefinition?.NinjaExchangeItems is { Count: > 0 }
            ? TradeValue(await exchangeProvider.GetInfo(item), DivineId)
            : await StashDivineValueAsync(item);
        var divineOrb = await exchangeProvider.GetInfo(itemDefinitionProvider.InvariantDictionary.GetValueOrDefault(DivineId));
        return new LootPrice(divineValue, Currency(divineOrb, ChaosId, ChaosAbbrev), Currency(divineOrb, ExaltedId, ExaltedAbbrev));
    }

    private async Task<double?> StashDivineValueAsync(Item item)
    {
        var stash = (await stashProvider.GetInfo(item)).FirstOrDefault();
        return stash == null || stash.DivineValue <= 0 ? null : (double)stash.DivineValue;
    }

    private static LootCurrency? Currency(List<NinjaCurrency> divineOrb, string currencyId, string abbrev)
    {
        var perDivine = TradeValue(divineOrb, currencyId);
        return perDivine == null ? null : new LootCurrency(abbrev, perDivine.Value);
    }

    private static double? TradeValue(List<NinjaCurrency> currencies, string currencyId)
    {
        var trade = currencies.SelectMany(currency => currency.Trades).FirstOrDefault(trade => trade.ExchangeId == currencyId);
        return trade == null || trade.Value <= 0 ? null : (double)trade.Value;
    }
}
