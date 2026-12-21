using Sidekick.Game;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Sidekick.Game.Stats;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;

/// <summary>
/// Items as Sidekick's parser returns them, built by hand. Exellion's <c>RareMap</c> test item is the model.
/// </summary>
internal static class TestItems
{
    public const string RareMapText = """
        Item Class: Waystones
        Rarity: Rare
        Twisted Vector
        Waystone (Tier 14)
        --------
        Monster Level: 78
        Revives Available: 2 (augmented)
        Item Rarity: +52% (augmented)
        Pack Size: +9% (augmented)
        Monster Rarity: +23% (augmented)
        Waystone Drop Chance: +95% (augmented)
        --------
        Item Level: 82
        --------
        20(20-25)% more Monster Life
        Players are periodically Cursed with Elemental Weakness — Unscalable Value
        40(50-40)% less effect of Curses on Monsters
        """;

    public static Item RareMap(string text = RareMapText, Rarity rarity = Rarity.Rare)
    {
        var item = new Item(GameType.Poe2, new OriginalText(text))
        {
            ItemClass = new ItemClassDefinition { Id = "Waystones", Type = ItemClass.Map },
            Name = "Twisted Vector",
            Type = "Waystone (Tier 14)",
            Stats =
            [
                Stat("#% more Monster Life", 20),
                Stat("Players are periodically Cursed with Elemental Weakness"),
                Stat("#% less effect of Curses on Monsters", -40, negate: true),
            ],
        };
        item.Properties.Rarity = rarity;
        item.Properties.MapTier = 14;
        item.Properties.RevivesAvailable = 2;
        item.Properties.ItemRarity = 52;
        item.Properties.MonsterPackSize = 9;
        item.Properties.MonsterRarity = 23;
        item.Properties.WaystoneDropChance = 95;
        return item;
    }

    public const string RareTabletText = """
        Item Class: Tablet
        Rarity: Rare
        Mythic Anthem
        Breach Tablet
        --------
        Item Level: 80
        --------
        { Implicit Modifier }
        Adds an Otherworldy Breach to a Map
        10 uses remaining
        --------
        { Prefix Modifier "Treasurer's" (Tier: 1) }
        Map contains 3(2-3) additional Rare Chests
        { Suffix Modifier "of the Devoted" (Tier: 1) }
        Map contains an additional Shrine
        { Suffix Modifier "of Devotion" (Tier: 1) }
        Deferring Favours at Ritual Altars in Map costs 28(30-20)% reduced Tribute
        --------
        Can be used in a personal Map Device to add modifiers to a Map.
        """;

    public static Item RareTablet(string text = RareTabletText)
    {
        var item = new Item(GameType.Poe2, new OriginalText(text))
        {
            ItemClass = new ItemClassDefinition { Id = "Tablet", Type = ItemClass.Tablet },
            Name = "Mythic Anthem",
            Type = "Breach Tablet",
            Stats =
            [
                new Stat(StatCategory.Pseudo, "10 uses remaining")
                {
                    Definitions = [new StatDefinition { Text = "# uses remaining" }],
                    Values = [10],
                },
                Stat("Map contains # additional Rare Chests", 3),
                Stat("Map contains an additional Shrine"),
                Stat("Deferring Favours at Ritual Altars in Map costs #% reduced Tribute", -28, negate: true),
            ],
        };
        item.Properties.Rarity = Rarity.Rare;
        return item;
    }

    /// <summary>
    /// A magic tablet has no name of its own, and its item type carries the affix names.
    /// </summary>
    public static Item MagicTablet()
    {
        var item = new Item(GameType.Poe2, new OriginalText("Item Class: Tablet\nRarity: Magic\nCollector's Irradiated Tablet\n--------\nAdds Irradiated to a Map\n1 use remaining"))
        {
            ItemClass = new ItemClassDefinition { Id = "Tablet", Type = ItemClass.Tablet },
            Type = "Collector's Irradiated Tablet",
            TradeItem = new TradeItem { Type = "Irradiated Tablet" },
            Stats = [Stat("#% increased Rarity of Items found in Map", 9)],
        };
        item.Properties.Rarity = Rarity.Magic;
        return item;
    }

    public static Item Ring()
    {
        var ring = new Item(GameType.Poe2, new OriginalText("Item Class: Rings\nRarity: Rare\nGloom Loop\nSapphire Ring\n--------\nItem Level: 74"))
        {
            ItemClass = new ItemClassDefinition { Id = "Rings", Type = ItemClass.Ring },
            Name = "Gloom Loop",
            Type = "Sapphire Ring",
        };
        ring.Properties.Rarity = Rarity.Rare;
        return ring;
    }

    /// <param name="shownValue">The value as Sidekick keeps it: negative for a stat text with <paramref name="negate"/>.</param>
    private static Stat Stat(string definitionText, double? shownValue = null, bool negate = false) => new(StatCategory.Explicit, definitionText)
    {
        Definitions = [new StatDefinition { Text = definitionText, Negate = negate }],
        Values = shownValue is { } value ? [value] : [],
    };
}
