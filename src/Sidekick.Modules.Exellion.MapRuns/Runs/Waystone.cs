namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// The waystone a run was opened with, as Exellion's <c>Waystone</c> stores it. Bonuses the waystone lacks are null.
/// </summary>
public sealed record Waystone
{
    public required string Name { get; init; }

    public int Tier { get; init; }

    public int MonsterLevel { get; init; }

    public required string Rarity { get; init; }

    public bool IsCorrupted { get; init; }

    public double? ItemRarity { get; init; }

    public double? PackSize { get; init; }

    public double? MonsterRarity { get; init; }

    public double? DropChance { get; init; }

    public int? Revives { get; init; }

    public required IReadOnlyList<WaystoneModifier> Modifiers { get; init; }
}
