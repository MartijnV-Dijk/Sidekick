using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Runs;

/// <summary>
/// A stored run as the dashboard shows it: a run without logged loot has an empty list, so the totals need no checks.
/// </summary>
public sealed record DashboardRun(MapRun Run, Waystone? Waystone, IReadOnlyList<LootItem> Loot)
{
    public IReadOnlyList<Tablet> Tablets => Run.Tablets ?? [];

    public bool HasDetails => Waystone != null || Tablets.Count > 0 || Loot.Count > 0;

    public static DashboardRun From(MapRun run) => new(run, run.Waystone, run.Loot ?? []);
}
