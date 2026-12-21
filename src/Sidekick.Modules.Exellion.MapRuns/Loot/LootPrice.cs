using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <param name="DivineValue">The price of one item, or null when poe.ninja has none.</param>
/// <param name="Currency">The exalted orb's rate, or null when poe.ninja has none.</param>
public sealed record LootPrice(double? DivineValue, LootCurrency? Currency);
