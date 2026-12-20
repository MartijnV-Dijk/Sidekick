using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.MapRuns.Waystones;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;

public class WaystoneCaptureTests
{
    private readonly Mock<IClientLogFollower> follower = new();

    private IRenderedComponent<WaystoneCapture> RenderWith(ComponentTestContext context, Item item)
    {
        context.Services.AddSingleton(follower.Object);
        return context.RenderComponent<WaystoneCapture>(parameters => parameters.AddCascadingValue(item));
    }

    [Fact]
    public void RemembersAPriceCheckedWaystoneForTheNextRun()
    {
        using var context = new ComponentTestContext();

        RenderWith(context, TestItems.RareMap());

        follower.Verify(x => x.RememberCheckedWaystone(It.Is<Waystone>(waystone => waystone.Tier == 14 && waystone.MonsterLevel == 78)), Times.Once);
    }

    [Fact]
    public void IgnoresOtherItems()
    {
        using var context = new ComponentTestContext();

        RenderWith(context, TestItems.Ring());

        follower.Verify(x => x.RememberCheckedWaystone(It.IsAny<Waystone>()), Times.Never);
    }

    [Fact]
    public void ShowsNothing()
    {
        using var context = new ComponentTestContext();

        var capture = RenderWith(context, TestItems.RareMap());

        Assert.Empty(capture.Markup.Trim());
    }
}
