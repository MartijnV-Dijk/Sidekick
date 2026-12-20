using Bunit;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Overlay;

public class StatChangeRowTests
{
    [Fact]
    public void ShowsAGainInGreenWithItsPercent()
    {
        using var context = new ComponentTestContext();

        var row = context.RenderComponent<StatChangeRow>(parameters => parameters.Add(x => x.Change, Change("FullDPS", 1234.5, true, 6.14, before: 20000)));

        var value = row.Query("span.tabular-nums");
        Assert.Contains("text-green-400", value.ClassName);
        Assert.Contains("+1,235", value.TextContent);
        Assert.Contains("(+6.1%)", value.TextContent);
        Assert.Equal("20,000 to 21,235", value.GetAttribute("title"));
    }

    [Fact]
    public void ShowsALossInRedWithoutAPercentWhenPathOfBuildingGivesNone()
    {
        using var context = new ComponentTestContext();

        var row = context.RenderComponent<StatChangeRow>(parameters => parameters.Add(x => x.Change, Change("LightningResist", -13, false, before: 75)));

        var value = row.Query("span.tabular-nums");
        Assert.Contains("text-red-400", value.ClassName);
        Assert.Equal("-13", value.ReadableText());
    }
}
