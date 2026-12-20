using System.Text.Json;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Runs;

/// <summary>
/// A stored run with its waystone and loot read once, since the totals add up the loot of every run on each render.
/// </summary>
public sealed record DashboardRun(MapRun Run, Waystone? Waystone, IReadOnlyList<LootItem> Loot)
{
    public bool HasDetails => Waystone != null || Loot.Count > 0;

    public static DashboardRun From(MapRun run) => new(
        run,
        TryRead<Waystone>(run.Waystone),
        TryRead<List<LootItem>>(run.Loot) ?? []);

    /// <summary>
    /// A waystone or loot list in a shape this version does not know shows as missing instead of breaking the page.
    /// </summary>
    private static T? TryRead<T>(JsonElement? json) where T : class
    {
        try
        {
            return json?.Deserialize<T>(MapRunStore.JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
