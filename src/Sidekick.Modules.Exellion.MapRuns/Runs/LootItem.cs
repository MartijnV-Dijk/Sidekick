namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// An item logged as loot of a run, as Exellion's <c>LootItem</c> stores it.
/// </summary>
/// <param name="DivineValue">The price of one item of the stack, or null when poe.ninja had no price.</param>
/// <param name="Currency">The exchange rate when the item was logged, used to show small values in that currency.</param>
/// <param name="AddedAt">Unix milliseconds.</param>
public sealed record LootItem(string Name, int StackSize, double? DivineValue, LootCurrency? Currency, long AddedAt);
