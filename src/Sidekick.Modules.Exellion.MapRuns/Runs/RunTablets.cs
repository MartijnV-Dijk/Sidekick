namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// One line of the tablets file.
/// </summary>
internal sealed record RunTablets(string RunId, IReadOnlyList<Tablet> Tablets);
