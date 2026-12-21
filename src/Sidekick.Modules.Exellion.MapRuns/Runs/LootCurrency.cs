using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <param name="Abbrev">How the currency is written after an amount, like <c>ex</c>.</param>
/// <param name="PerDivine">How many of this currency one divine orb buys.</param>
public sealed record LootCurrency(
    string Abbrev,
    [property: JsonConverter(typeof(JavaScriptNumberConverter))] double PerDivine);
