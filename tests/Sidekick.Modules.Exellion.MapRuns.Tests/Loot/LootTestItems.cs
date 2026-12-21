using Sidekick.Game;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Loot;

/// <summary>
/// Items as Sidekick's parser returns them, built by hand. Exellion's loot capture test items are the model.
/// </summary>
internal static class LootTestItems
{
    public const string ExaltedStackText = """
        Item Class: Stackable Currency
        Rarity: Currency
        Exalted Orb
        --------
        Stack Size: 12/20
        --------
        Augments a Magic or Rare item with a new random modifier
        --------
        Right click this item then left click a magic or rare item to apply it.
        """;

    public static Item ExaltedStack(string text = ExaltedStackText) => new(GameType.Poe2, new OriginalText(text))
    {
        Type = "Exalted Orb",
        Definition = new ItemDefinition { Name = "Exalted Orb" },
    };

    public static Item Ring() => new(GameType.Poe2, new OriginalText("Item Class: Rings\nRarity: Rare\nGloom Loop\nSapphire Ring\n--------\nItem Level: 74"))
    {
        Name = "Gloom Loop",
        Type = "Sapphire Ring",
        Definition = new ItemDefinition { Name = "Sapphire Ring" },
    };
}
