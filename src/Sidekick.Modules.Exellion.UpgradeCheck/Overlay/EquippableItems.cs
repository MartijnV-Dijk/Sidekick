using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Overlay;

public static class EquippableItems
{
    /// <summary>
    /// Everything a gear slot takes besides what <see cref="ItemClassDefinition.IsWeapon"/> covers, which misses flails.
    /// Jewels are left out: Path of Building compares them against tree sockets, which the worker doesn't support yet.
    /// </summary>
    private static readonly HashSet<ItemClass> OtherEquippableClasses =
    [
        ItemClass.Amulet,
        ItemClass.Belt,
        ItemClass.Ring,
        ItemClass.BodyArmour,
        ItemClass.Boots,
        ItemClass.Gloves,
        ItemClass.Helmet,
        ItemClass.Quiver,
        ItemClass.Shield,
        ItemClass.Focus,
        ItemClass.Buckler,
        ItemClass.Flask,
        ItemClass.LifeFlask,
        ItemClass.ManaFlask,
        ItemClass.Charms,
        ItemClass.Flail,
    ];

    public static bool CanCompare(Item item)
    {
        var itemClass = item.ItemClass;
        if (itemClass == null || item.Properties.Unidentified) return false;
        return itemClass.IsWeapon() || OtherEquippableClasses.Contains(itemClass.Type);
    }
}
