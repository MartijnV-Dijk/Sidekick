using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Common.Settings;
using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.MapRuns.Marks;
using Sidekick.Modules.Exellion.MapRuns.Tests.Waystones;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Marks;

public class MarkedModifiersTests
{
    private readonly Mock<ISettingsService> settings = new();

    private IRenderedComponent<MarkedModifiers> RenderWith(ComponentTestContext context, Item item, Dictionary<string, ModifierMark>? savedMarks = null)
    {
        settings.Setup(x => x.GetObjectAsync<Dictionary<string, ModifierMark>>(MapRunSettingKeys.ModifierMarks)).ReturnsAsync(savedMarks);
        context.Services.AddSingleton(settings.Object);
        return context.RenderComponent<MarkedModifiers>(parameters => parameters.AddCascadingValue(item));
    }

    [Fact]
    public void ShowsEveryWaystoneModifierUnmarked()
    {
        using var context = new ComponentTestContext();

        var marks = RenderWith(context, TestItems.RareMap());

        var buttons = marks.QueryAll("button");
        Assert.Equal(
            ["#% more Monster Life", "Players are periodically Cursed with Elemental Weakness", "#% less effect of Curses on Monsters"],
            buttons.Select(button => button.ReadableText()));
        Assert.All(buttons, button => Assert.Equal("None", button.GetAttribute("data-mark")));
    }

    [Fact]
    public void ShowsTheMarksSavedEarlier()
    {
        using var context = new ComponentTestContext();

        var marks = RenderWith(context, TestItems.RareMap(), new Dictionary<string, ModifierMark>
        {
            ["#% more Monster Life"] = ModifierMark.Deadly,
            ["#% less effect of Curses on Monsters"] = ModifierMark.Good,
        });

        var buttons = marks.QueryAll("button");
        Assert.Equal(["Deadly", "None", "Good"], buttons.Select(button => button.GetAttribute("data-mark")));
        Assert.Contains("bg-red-700", buttons[0].ClassName);
        Assert.Contains("bg-green-700", buttons[2].ClassName);
    }

    [Fact]
    public void MarksTabletModifiersButNotTheUsesLeft()
    {
        using var context = new ComponentTestContext();

        var marks = RenderWith(context, TestItems.RareTablet(), new Dictionary<string, ModifierMark>
        {
            ["Map contains an additional Shrine"] = ModifierMark.Warning,
        });

        var buttons = marks.QueryAll("button");
        Assert.Equal(
            ["Map contains # additional Rare Chests", "Map contains an additional Shrine", "Deferring Favours at Ritual Altars in Map costs #% reduced Tribute"],
            buttons.Select(button => button.ReadableText()));
        Assert.Equal("Warning", buttons[1].GetAttribute("data-mark"));
    }

    [Fact]
    public void ClickingCyclesThroughDeadlyWarningAndGoodBackToUnmarked()
    {
        using var context = new ComponentTestContext();
        var marks = RenderWith(context, TestItems.RareMap());

        var seenMarks = new List<string?>();
        for (var click = 0; click < 4; click++)
        {
            marks.QueryAll("button")[0].Click();
            seenMarks.Add(marks.QueryAll("button")[0].GetAttribute("data-mark"));
        }

        Assert.Equal(["Deadly", "Warning", "Good", "None"], seenMarks);
    }

    [Fact]
    public void SavesTheMarkUnderTheModifierTextWithoutItsRoll()
    {
        using var context = new ComponentTestContext();
        var marks = RenderWith(context, TestItems.RareMap(), new Dictionary<string, ModifierMark>
        {
            ["Monsters reflect #% of Physical Damage"] = ModifierMark.Deadly,
        });

        marks.QueryAll("button")[0].Click();

        settings.Verify(x => x.SetAsync(
            MapRunSettingKeys.ModifierMarks,
            It.Is<Dictionary<string, ModifierMark>>(saved =>
                saved.Count == 2
                && saved["#% more Monster Life"] == ModifierMark.Deadly
                && saved["Monsters reflect #% of Physical Damage"] == ModifierMark.Deadly)));
    }

    public static TheoryData<string> UnmarkableItems => ["unique waystone", "ring"];

    [Theory]
    [MemberData(nameof(UnmarkableItems))]
    public void ShowsNothingForUniqueWaystonesAndOtherItems(string itemName)
    {
        using var context = new ComponentTestContext();
        var item = itemName == "ring" ? TestItems.Ring() : TestItems.RareMap(rarity: Rarity.Unique);

        var marks = RenderWith(context, item);

        Assert.Empty(marks.Markup.Trim());
    }
}
