using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

public interface ILootPricer
{
    Task<LootPrice> PriceAsync(Item item);
}
