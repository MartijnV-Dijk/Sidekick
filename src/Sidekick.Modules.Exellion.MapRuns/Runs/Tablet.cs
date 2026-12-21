using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// A precursor tablet a run was opened with. Exellion has no tablets, so this shape is Sidekick's own.
/// </summary>
public sealed record Tablet
{
    /// <summary>
    /// The rare or unique name, like "Mythic Anthem". Normal and magic tablets have none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>
    /// The base type, like "Breach Tablet", which says what the tablet adds to the map.
    /// </summary>
    public required string Type { get; init; }

    public required string Rarity { get; init; }

    public required IReadOnlyList<WaystoneModifier> Modifiers { get; init; }

    /// <summary>
    /// Record equality compares the modifier lists by reference, which tells two checks of the same tablet apart.
    /// </summary>
    public bool IsSameTabletAs(Tablet other) =>
        Name == other.Name && Type == other.Type && Rarity == other.Rarity && Modifiers.SequenceEqual(other.Modifiers);
}
