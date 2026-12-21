using Bunit;
using Sidekick.Modules.Exellion.Dashboard.Components;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.Testing;
using Xunit;
using static Sidekick.Modules.Exellion.Dashboard.Tests.Fixtures;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Components;

public class LootListTests
{
    private static readonly LootItem[] Loot =
    [
        Fixtures.Loot(stackSize: 12, addedAt: 1),
        Divine(addedAt: 2),
        Fixtures.Loot("Gloom Loop", divineValue: null, addedAt: 3),
    ];

    private static IRenderedComponent<LootList> Render(ComponentTestContext context) =>
        context.RenderComponent<LootList>(parameters => parameters.Add(list => list.Loot, Loot));

    [Fact]
    public void ListsEachItemWithItsValue()
    {
        using var context = new ComponentTestContext();

        var list = Render(context);

        Assert.Equal(["Exalted Orb", "Divine Orb", "Gloom Loop"], list.QueryAll("li > span:first-child").Select(name => name.FirstChild!.TextContent.Trim()));
        Assert.Equal(["3.0 c · 0.12 div", "25 c · 1.00 div", "no price"], list.QueryAll("li > span:last-child").Select(value => value.ReadableText()));
    }

    [Fact]
    public void ShowsTheStackSizeOnlyForStacks()
    {
        using var context = new ComponentTestContext();

        var list = Render(context);

        Assert.Equal(["x12"], list.QueryAll("li > span:first-child > span").Select(stack => stack.ReadableText()));
    }

    [Fact]
    public void GreysOutItemsWithoutAPrice()
    {
        using var context = new ComponentTestContext();

        var list = Render(context);

        Assert.Contains("text-stone-500", list.ElementWithText("span", "no price").ClassName);
    }
}
