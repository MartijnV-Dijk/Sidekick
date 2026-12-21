using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Tablets;

/// <param name="UsesRemaining">How many more maps the tablet goes into, as its "uses remaining" line says.</param>
public sealed record CheckedTablet(Tablet Tablet, int UsesRemaining);
