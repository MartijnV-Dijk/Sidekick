using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <param name="Matcher">The modifier text with <c>#</c> where the roll goes.</param>
/// <param name="Roll">The number the game shows, or null for a modifier without one.</param>
public sealed record WaystoneModifier(
    string Matcher,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? Roll);
