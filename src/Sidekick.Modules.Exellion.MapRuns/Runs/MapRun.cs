using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// One map instance, in the shape and property order of Exellion's <c>MapRun</c>, so both apps read and write the same
/// run history file. Times are Unix milliseconds.
/// </summary>
public sealed record MapRun
{
    public required string Id { get; init; }

    /// <summary>
    /// Kept as Exellion wrote it until the waystone capture is ported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? Waystone { get; init; }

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
    /// Kept as Exellion wrote it until loot logging is ported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? Loot { get; init; }
}
