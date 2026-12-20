using Bunit;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class TabletDetailsTests
{
    private static IRenderedComponent<TabletDetails> Render(ComponentTestContext context, params Tablet[] tablets) =>
        context.RenderComponent<TabletDetails>(parameters => parameters.Add(details => details.Tablets, tablets));

    [Fact]
    public void ShowsEachTabletWithItsNameAndType()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, BreachTablet, IrradiatedTablet);

        Assert.Equal(
            [["Mythic Anthem", "Breach Tablet"], ["Irradiated Tablet"]],
            details.QueryAll("li.tablet").Select(tablet => tablet.QuerySelectorAll(".flex > span").Select(part => part.ReadableText()).ToArray()));
    }

    [Fact]
    public void ListsEveryModifierWithItsRoll()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, BreachTablet);

        Assert.Equal(
            ["Map contains 3 additional Rare Chests", "Map contains an additional Shrine"],
            details.QueryAll("li.tablet li").Select(modifier => modifier.ReadableText()));
    }

    [Fact]
    public void ColoursTheTabletByItsRarity()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, BreachTablet, IrradiatedTablet);

        Assert.Contains("text-yellow-300", details.ElementWithText(".flex > span", "Mythic Anthem").ClassName);
        Assert.Contains("text-blue-300", details.ElementWithText(".flex > span", "Irradiated Tablet").ClassName);
    }

    [Fact]
    public void SaysSoWhenATabletHasNoModifiers()
    {
        using var context = new ComponentTestContext();

        var details = Render(context, IrradiatedTablet);

        Assert.Equal("No modifiers", details.Query("p").ReadableText());
    }
}
