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
    private const string ExaltedId = "exalted";

    /// <summary>
    /// Exellion writes small values in exalted orbs by default.
    /// </summary>
    private const string ExaltedAbbrev = "ex";

    public async Task<LootPrice> PriceAsync(Item item)
    {
        var divineValue = item.InvariantDefinition?.NinjaExchangeItems is { Count: > 0 }
            ? TradeValue(await exchangeProvider.GetInfo(item), DivineId)
            : await StashDivineValueAsync(item);
        return new LootPrice(divineValue, await ExaltedCurrencyAsync());
    }

    private async Task<double?> StashDivineValueAsync(Item item)
    {
        var stash = (await stashProvider.GetInfo(item)).FirstOrDefault();
        return stash == null ? null : (double)stash.DivineValue;
    }

    private async Task<LootCurrency?> ExaltedCurrencyAsync()
    {
        var divineOrb = itemDefinitionProvider.InvariantDictionary.GetValueOrDefault(DivineId);
        var exaltedPerDivine = TradeValue(await exchangeProvider.GetInfo(divineOrb), ExaltedId);
        return exaltedPerDivine == null ? null : new LootCurrency(ExaltedAbbrev, exaltedPerDivine.Value);
    }

    private static double? TradeValue(List<NinjaCurrency> currencies, string currencyId)
    {
        var trade = currencies.SelectMany(currency => currency.Trades).FirstOrDefault(trade => trade.ExchangeId == currencyId);
        return trade == null || trade.Value <= 0 ? null : (double)trade.Value;
    }
}
