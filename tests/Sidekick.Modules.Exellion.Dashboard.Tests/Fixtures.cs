using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Tests;

internal static class Fixtures
{
    public const long Minute = 60_000;

    public static LootCurrency Exalted { get; } = new("ex", 100);

    public static Waystone RareTier14 { get; } = new()
    {
        Name = "Waystone (Tier 14)",
        Tier = 14,
        MonsterLevel = 78,
        Rarity = "Rare",
        IsCorrupted = true,
        ItemRarity = 52,
        PackSize = 9,
        Revives = 2,
        Modifiers =
        [
            new WaystoneModifier("#% more Monster Life", 20),
            new WaystoneModifier("Monsters are Armoured", null),
        ],
    };

    public static Tablet BreachTablet { get; } = new()
    {
        Name = "Mythic Anthem",
        Type = "Breach Tablet",
        Rarity = "Rare",
        Modifiers =
        [
            new WaystoneModifier("Map contains # additional Rare Chests", 3),
            new WaystoneModifier("Map contains an additional Shrine", null),
        ],
    };

    public static Tablet IrradiatedTablet { get; } = new() { Type = "Irradiated Tablet", Rarity = "Magic", Modifiers = [] };

    public static MapRun MapRun(string id = "run", long? startedAt = null)
    {
        var started = startedAt ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return new MapRun
        {
            Id = id,
            AreaId = "MapSwampTower",
            AreaLevel = 79,
            Seed = 1,
            Character = "Shadow",
            StartedAt = started,
            LastActiveAt = started + 5 * Minute,
            ActiveMs = 5 * Minute,
            Entries = 1,
            Deaths = 0,
            SideAreas = [],
            Finished = true,
        };
    }

    public static DashboardRun Run(MapRun run, Waystone? waystone = null, IReadOnlyList<LootItem>? loot = null) =>
        new(run, waystone, loot ?? []);

    public static DashboardRun Run(Waystone? waystone = null, IReadOnlyList<LootItem>? loot = null) =>
        Run(MapRun(), waystone, loot);

    public static LootItem Loot(string name = "Exalted Orb", int stackSize = 1, double? divineValue = 0.01, long addedAt = 1, LootCurrency? currency = null) =>
        new(name, stackSize, divineValue, currency ?? Exalted, addedAt);

    public static LootItem Divine(long addedAt = 1) => Loot("Divine Orb", divineValue: 1, addedAt: addedAt);
}
