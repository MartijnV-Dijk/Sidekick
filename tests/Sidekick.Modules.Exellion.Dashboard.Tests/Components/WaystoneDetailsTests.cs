using Bunit;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class WaystoneDetailsTests
{
    private static IRenderedComponent<WaystoneDetails> Render(ComponentTestContext context, Waystone waystone) =>
        context.RenderComponent<WaystoneDetails>(parameters => parameters.Add(details => details.Waystone, waystone));

    [Fact]
    public void ListsEveryModifierWithItsRoll()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, RareTier14);

        Assert.Equal(["20% more Monster Life", "Monsters are Armoured"], details.QueryAll("li").Select(modifier => modifier.ReadableText()));
    }

    [Fact]
    public void ShowsBonusesAsPercentagesAndLevelsAsPlainNumbers()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, RareTier14);

        Assert.Equal("78", details.ValueOf("Monster level"));
        Assert.Equal("+52%", details.ValueOf("Item rarity"));
        Assert.Equal("+9%", details.ValueOf("Pack size"));
        Assert.Equal("2", details.ValueOf("Revives"));
    }

    [Fact]
    public void LeavesOutBonusesTheWaystoneDoesNotHave()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, RareTier14);

        Assert.Empty(details.ValuesOf("Monster rarity"));
        Assert.Empty(details.ValuesOf("Waystone drop chance"));
    }

    [Fact]
    public void SaysSoWhenAWaystoneHasNoModifiers()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, RareTier14 with { Rarity = "Normal", Modifiers = [] });

        Assert.Equal("No modifiers", details.Query("p").ReadableText());
    }
}
