using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Tablets;
using Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Tablets;

public class TabletCaptureTests
{
    private readonly Mock<IClientLogFollower> follower = new();

    private IRenderedComponent<TabletCapture> RenderWith(ComponentTestContext context, Item item)
    {
        context.Services.AddSingleton(follower.Object);
        return context.RenderComponent<TabletCapture>(parameters => parameters.AddCascadingValue(item));
    }

    [Fact]
    public void RemembersAPriceCheckedTabletForTheNextRuns()
    {
        using var context = new ComponentTestContext();

        RenderWith(context, TestItems.RareTablet());

        follower.Verify(x => x.RememberCheckedTablet(It.Is<CheckedTablet>(tablet => tablet.Tablet.Name == "Mythic Anthem" && tablet.UsesRemaining == 10)), Times.Once);
    }

    [Fact]
    public void IgnoresOtherItems()
    {
        using var context = new ComponentTestContext();

        RenderWith(context, TestItems.RareMap());

        follower.Verify(x => x.RememberCheckedTablet(It.IsAny<CheckedTablet>()), Times.Never);
    }

    [Fact]
    public void ShowsNothing()
    {
        using var context = new ComponentTestContext();

        var capture = RenderWith(context, TestItems.RareTablet());

        Assert.Empty(capture.Markup.Trim());
    }
}
