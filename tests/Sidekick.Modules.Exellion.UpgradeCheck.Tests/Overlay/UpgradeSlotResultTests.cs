using Bunit;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class UpgradeSlotResultTests
{
    private static readonly PobSlotComparison RingUpgrade = Slot("Ring 1",
                                                               Change("FullDPS", 500, true, 6.1),
                                                               Change("TotalEHP", 300, true, 3.8),
                                                               Change("Life", 41, true),
                                                               Change("LightningResist", -13, false, before: 75));

    [Fact]
    public void ShowsTheSlotTheVerdictAndTheKeyStats()
    {
        using var context = new ComponentTestContext();

        var result = context.RenderComponent<UpgradeSlotResult>(parameters => parameters.Add(x => x.Comparison, RingUpgrade));

        Assert.StartsWith("Ring 1 replacing Old ring", result.Query("span.truncate").ReadableText());
        Assert.Equal("Upgrade", result.Query("span.rounded").ReadableText());
        Assert.Equal(3, result.QueryAll("li").Count);
    }

    [Fact]
    public void NamesAnEmptySlot()
    {
        using var context = new ComponentTestContext();
        var emptySlot = RingUpgrade with { Replacing = null };

        var result = context.RenderComponent<UpgradeSlotResult>(parameters => parameters.Add(x => x.Comparison, emptySlot));

        Assert.Contains("replacing an empty slot", result.Query("span.truncate").ReadableText());
    }

    [Fact]
    public void WarnsAboutAResistanceThatDrops()
    {
        using var context = new ComponentTestContext();

        var result = context.RenderComponent<UpgradeSlotResult>(parameters => parameters.Add(x => x.Comparison, RingUpgrade));

        Assert.Contains("LightningResist drops to 62%", result.Markup);
    }

    [Fact]
    public void ShowsEveryChangeOnRequest()
    {
        using var context = new ComponentTestContext();
        var result = context.RenderComponent<UpgradeSlotResult>(parameters => parameters.Add(x => x.Comparison, RingUpgrade));

        result.QueryAll("button").Single(button => button.ReadableText() == "Show all 4 changes").Click();

        Assert.Equal(7, result.QueryAll("li").Count);
        Assert.Contains(result.QueryAll("button"), button => button.ReadableText() == "Hide changes");
    }

    [Fact]
    public void ReportsTheSlotWhenThePlayerEquipsTheItem()
    {
        using var context = new ComponentTestContext();
        string? equippedSlot = null;
        var result = context.RenderComponent<UpgradeSlotResult>(parameters => parameters
                                                                    .Add(x => x.Comparison, RingUpgrade)
                                                                    .Add(x => x.OnEquip, slot => equippedSlot = slot));

        result.QueryAll("button").Single(button => button.ReadableText() == "I equipped this").Click();

        Assert.Equal("Ring 1", equippedSlot);
    }
}
