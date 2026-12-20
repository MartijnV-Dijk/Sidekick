using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class BuildStatusLineTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 20, 0, 0, TimeSpan.Zero);

    private static ComponentTestContext CreateContext()
    {
        var context = new ComponentTestContext();
        context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Now));
        return context;
    }

    [Fact]
    public void ShowsWhenTheBuildWasSaved()
    {
        using var context = CreateContext();
        var build = new PobBuildStatus("Assassin", Now.AddMinutes(-5), []);

        var line = context.RenderComponent<BuildStatusLine>(parameters => parameters.Add(x => x.Build, build));

        Assert.Equal("Compared with Assassin, saved 5 minutes ago", line.Query("p").ReadableText());
        Assert.Empty(line.QueryAll(".text-yellow-500"));
    }

    [Fact]
    public void MarksABuildSavedOverADayAgo()
    {
        using var context = CreateContext();
        var build = new PobBuildStatus("Assassin", Now.AddDays(-3), []);

        var line = context.RenderComponent<BuildStatusLine>(parameters => parameters.Add(x => x.Build, build));

        Assert.Equal("saved 3 days ago", line.Query(".text-yellow-500").TextContent);
    }

    [Fact]
    public void ListsEquippedItemsAndOffersTheBuildFileAgain()
    {
        using var context = CreateContext();
        var build = new PobBuildStatus("Assassin", Now, [new EquippedItem("Ring 1", "Gloom Loop")]);
        var reloaded = false;

        var line = context.RenderComponent<BuildStatusLine>(parameters => parameters
                                                                .Add(x => x.Build, build)
                                                                .Add(x => x.OnReload, () => reloaded = true));
        line.Query("button").Click();

        Assert.StartsWith("Equipped since then: Gloom Loop (Ring 1).", line.QueryAll("p")[1].ReadableText());
        Assert.True(reloaded);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
