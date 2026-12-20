using System.Text.Json;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Runs;

/// <summary>
/// A stored run with its loot read once, since the totals add up the loot of every run on each render.
/// </summary>
public sealed record DashboardRun(MapRun Run, Waystone? Waystone, IReadOnlyList<LootItem> Loot)
{
    public IReadOnlyList<Tablet> Tablets => Run.Tablets ?? [];

    public bool HasDetails => Waystone != null || Tablets.Count > 0 || Loot.Count > 0;

    public static DashboardRun From(MapRun run) => new(run, run.Waystone, TryReadLoot(run.Loot));

    /// <summary>
    /// A loot list in a shape this version does not know shows as missing instead of breaking the page.
    /// </summary>
    private static List<LootItem> TryReadLoot(JsonElement? json)
    {
        try
        {
            return json?.Deserialize<List<LootItem>>(MapRunStore.JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
