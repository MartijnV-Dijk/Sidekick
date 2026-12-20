using Sidekick.Game;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests;

internal static class TestItems
{
    public static Item Of(ItemClass itemClass, string text = "Item Class: Rings\nRarity: Rare\nGloom Loop\nSapphire Ring") =>
        new(GameType.Poe2, new OriginalText(text))
        {
            ItemClass = new ItemClassDefinition { Id = itemClass.ToString(), Type = itemClass },
        };
}
