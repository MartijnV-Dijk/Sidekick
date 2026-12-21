using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// The waystone a run was opened with, as Exellion's <c>Waystone</c> stores it. Bonuses the waystone lacks are null
/// and left out of the JSON, like the undefined values Exellion's <c>JSON.stringify</c> drops.
/// </summary>
public sealed record Waystone
{
    public required string Name { get; init; }

    public int Tier { get; init; }

    public int MonsterLevel { get; init; }

    public required string Rarity { get; init; }

    public bool IsCorrupted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ItemRarity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PackSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MonsterRarity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? DropChance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Revives { get; init; }

    public required IReadOnlyList<WaystoneModifier> Modifiers { get; init; }
}
