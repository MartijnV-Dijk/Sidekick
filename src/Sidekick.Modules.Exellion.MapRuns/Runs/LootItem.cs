using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// An item logged as loot of a run, as Exellion's <c>LootItem</c> stores it.
/// </summary>
/// <param name="StackSize">The whole stack, since a stack is logged in one press.</param>
/// <param name="DivineValue">The price of one item of the stack, or null when poe.ninja had no price.</param>
/// <param name="Currency">The exchange rate when the item was logged, used to show small values in that currency.</param>
/// <param name="AddedAt">Unix milliseconds.</param>
public sealed record LootItem(
    string Name,
    int StackSize,
    [property: JsonConverter(typeof(JavaScriptNumberConverter))] double? DivineValue,
    LootCurrency? Currency,
    long AddedAt)
{
    /// <summary>
    /// The whole stack's value, an unpriced item counting as nothing.
    /// </summary>
    public double TotalDivines() => (DivineValue ?? 0) * StackSize;
}
