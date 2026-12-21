using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// One map instance, in the shape and property order of Exellion's <c>MapRun</c>, so both apps read and write the same
/// run history file. Times are Unix milliseconds.
/// </summary>
public sealed record MapRun
{
    public required string Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Waystone? Waystone { get; init; }

    public required string AreaId { get; init; }

    public int AreaLevel { get; init; }

    public long Seed { get; init; }

    public string? Character { get; init; }

    public required long StartedAt { get; init; }

    public long LastActiveAt { get; init; }

    public required long ActiveMs { get; init; }

    public int Entries { get; init; }

    public int Deaths { get; init; }

    public required IReadOnlyList<string> SideAreas { get; init; }

    public required bool Finished { get; init; }

    /// <summary>
    /// Exellion's recorder adds loot to a run after it started, so loot is the last property of a line.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<LootItem>? Loot { get; init; }

    /// <summary>
    /// Not part of Exellion's run, so <see cref="MapRunStore"/> keeps it in a file of its own. Null for a run opened
    /// without tablets.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyList<Tablet>? Tablets { get; init; }
}
