using Sidekick.Common.Initialization;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Game.Providers;

namespace Sidekick.Modules.Exellion.NinjaPrices;

/// <summary>
/// Once Sidekick has read its item definitions, links the Path of Exile 2 items it would leave without a poe.ninja
/// price, so price checks, loot and price tags price every overview Exellion priced. Only the invariant definitions
/// are filled, since every poe.ninja lookup goes through those.
/// </summary>
public sealed class NinjaLinkFiller(
    ISettingsService settingsService,
    NinjaProvider ninjaProvider,
    ItemDefinitionProvider itemDefinitionProvider) : IInitializableService
{
    public async Task Initialize()
    {
        if (await settingsService.GetGameAsync() != GameType.Poe2) return;

        var extraItems = ExtraNinjaItems.Load();
        NinjaLinks.Fill(
            itemDefinitionProvider.InvariantDefinitions,
            [.. ninjaProvider.ExchangeItems.Values.SelectMany(items => items), .. extraItems.Exchange.Where(item => !ninjaProvider.ExchangeItems.ContainsKey(item.DetailsId))],
            [.. ninjaProvider.StashItems.Values.SelectMany(items => items), .. extraItems.Stash.Where(item => !ninjaProvider.StashItems.ContainsKey(item.DetailsId))]);
    }
}
