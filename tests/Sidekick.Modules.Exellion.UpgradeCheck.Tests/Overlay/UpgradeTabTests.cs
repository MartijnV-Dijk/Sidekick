using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Common.Ui.Tabs;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class UpgradeTabTests
{
    private readonly Mock<IUpgradeChecker> checker = new();

    private IRenderedComponent<CascadingValue<Item>> RenderTab(ComponentTestContext context, Item item)
    {
        context.Services.AddSingleton(new UpgradeCheckSession(checker.Object));
        return context.RenderComponent<CascadingValue<Item>>(parameters => parameters
                                                                .Add(x => x.Value, item)
                                                                .Add(x => x.IsFixed, true)
                                                                .AddChildContent<TabList>(tabs => tabs.AddChildContent<UpgradeTab>()));
    }

    [Fact]
    public void NamesTheVerdictOfTheBestSlot()
    {
        using var context = new ComponentTestContext();
        checker.Setup(x => x.HasBuildFile).Returns(true);
        checker.Setup(x => x.CompareAsync(It.IsAny<string>()))
            .ReturnsAsync(UpgradeCheckSessionTests.ResultWith(Slot("Ring 1", Change("FullDPS", 5, true, 1), Change("TotalEHP", -5, false, -1))));

        var tab = RenderTab(context, TestItems.Of(ItemClass.Ring));

        tab.WaitForAssertion(() => Assert.Equal("PoB: Trade-off", tab.Query("button").ReadableText()));
    }

    [Fact]
    public void KeepsItsNameWithoutABuildFile()
    {
        using var context = new ComponentTestContext();
        checker.Setup(x => x.HasBuildFile).Returns(false);

        var tab = RenderTab(context, TestItems.Of(ItemClass.Ring));

        Assert.Equal("Upgrade check", tab.Query("button").ReadableText());
    }

    [Fact]
    public void IsHiddenForItemsPathOfBuildingCannotCompare()
    {
        using var context = new ComponentTestContext();

        var tab = RenderTab(context, TestItems.Of(ItemClass.Map));

        Assert.Empty(tab.QueryAll("button"));
        checker.Verify(x => x.CompareAsync(It.IsAny<string>()), Times.Never);
    }
}
