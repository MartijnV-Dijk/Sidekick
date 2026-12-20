using System.Text.RegularExpressions;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Items;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.Waystones;

/// <summary>
/// Turns a price checked item into the waystone Exellion stores for it, a port of Exellion's <c>waystoneFromItem</c>.
/// </summary>
public static partial class WaystoneReader
{
    /// <returns>Null for anything but a waystone with a monster level, which unique waystones are not.</returns>
    public static Waystone? FromItem(Item item)
    {
        if (item.ItemClass?.Type != ItemClass.Map || item.Properties.Rarity is not (Rarity.Normal or Rarity.Magic or Rarity.Rare)) return null;
        if (item.Type == null || item.Properties.MapTier <= 0 || ItemReading.ReadLineNumber(item, MonsterLevelLine()) is not { } monsterLevel) return null;

        return new Waystone
        {
            Name = item.Type,
            Tier = item.Properties.MapTier,
            MonsterLevel = monsterLevel,
            Rarity = item.Properties.Rarity.ToString(),
            IsCorrupted = item.Properties.Corrupted || item.Properties.TwiceCorrupted,
            ItemRarity = Bonus(item.Properties.ItemRarity),
            PackSize = Bonus(item.Properties.MonsterPackSize),
            MonsterRarity = Bonus(item.Properties.MonsterRarity),
            DropChance = Bonus(item.Properties.WaystoneDropChance),
            Revives = ItemReading.ReadLineNumber(item, RevivesLine()),
            Modifiers = item.Stats.Select(ItemReading.Modifier).ToList(),
        };
    }

    private static double? Bonus(int value) => value == 0 ? null : value;

    /// <summary>
    /// Sidekick's game texts have no label for a PoE2 waystone's monster level, and its revive count is 0 both for
    /// "Revives Available: 0" and for a waystone without that line, which Exellion stores without revives. So both
    /// come from the English item text, the way Exellion reads them.
    /// </summary>
    [GeneratedRegex("^Monster Level: ([0-9]+)")]
    private static partial Regex MonsterLevelLine();

    [GeneratedRegex("^Revives Available: ([0-9]+)")]
    private static partial Regex RevivesLine();
}
