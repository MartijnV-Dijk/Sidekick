using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <param name="DivineValue">The price of one item, or null when poe.ninja has none.</param>
/// <param name="Currency">The chaos orb's rate, which loot is stored with, or null when poe.ninja has none.</param>
/// <param name="Exalted">The exalted orb's rate, for prices too small to show in chaos, or null when poe.ninja has none.</param>
public sealed record LootPrice(double? DivineValue, LootCurrency? Currency, LootCurrency? Exalted = null);
