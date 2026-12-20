namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <param name="Matcher">The modifier text with <c>#</c> where the roll goes.</param>
public sealed record WaystoneModifier(string Matcher, double? Roll);
