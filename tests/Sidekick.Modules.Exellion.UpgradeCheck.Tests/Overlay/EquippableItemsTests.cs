using Sidekick.Game.ItemClasses;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class EquippableItemsTests
{
    [Theory]
    [InlineData(ItemClass.Ring)]
    [InlineData(ItemClass.BodyArmour)]
    [InlineData(ItemClass.Dagger)]
    [InlineData(ItemClass.Flail)]
    [InlineData(ItemClass.Charms)]
    [InlineData(ItemClass.Quiver)]
    public void ComparesGear(ItemClass itemClass)
    {
        Assert.True(EquippableItems.CanCompare(TestItems.Of(itemClass)));
    }

    [Theory]
    [InlineData(ItemClass.Map)]
    [InlineData(ItemClass.Jewel)]
    [InlineData(ItemClass.ActiveSkillGem)]
    public void SkipsEverythingElse(ItemClass itemClass)
    {
        Assert.False(EquippableItems.CanCompare(TestItems.Of(itemClass)));
    }

    [Fact]
    public void SkipsUnidentifiedGear()
    {
        var item = TestItems.Of(ItemClass.Ring);
        item.Properties.Unidentified = true;

        Assert.False(EquippableItems.CanCompare(item));
    }
}
