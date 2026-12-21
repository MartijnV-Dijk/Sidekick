using Bunit;
using Bunit.TestDoubles;
using Sidekick.Common.Ui.App;
using Sidekick.Common.Ui.Menu;
using Sidekick.Common.Ui.Navigation;
using Sidekick.Common.Ui.Settings;
using Sidekick.Modules.Exellion.MapRuns.Settings;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Settings;

public class MapRunsSettingsPageTests
{
    private static IRenderedComponent<MapRunsSettingsPage> Render(ComponentTestContext context)
    {
        context.ComponentFactories.AddStub<SidekickSettingsMenu>();
        context.ComponentFactories.AddStub<NavigationSidebar>();
        context.ComponentFactories.AddStub<AppUpdate>();
        context.ComponentFactories.AddStub<ClientLogImporter>();
        context.ComponentFactories.AddStub<SettingKeybindEditor>();
        return context.RenderComponent<MapRunsSettingsPage>();
    }

    [Fact]
    public void HoldsTheImport()
    {
        using var context = new ComponentTestContext();

        var page = Render(context);

        Assert.Contains("Map runs", page.Query("legend").ReadableText());
        Assert.Single(page.FindComponents<Stub<ClientLogImporter>>());
    }

    [Fact]
    public void LetsTheLootHotkeyBeChanged()
    {
        using var context = new ComponentTestContext();

        var page = Render(context);

        var editor = Assert.Single(page.FindComponents<Stub<SettingKeybindEditor>>());
        Assert.Equal(MapRunSettingKeys.KeyLogLoot, editor.Instance.Parameters.Get(parameter => parameter.SettingKey));
        Assert.Contains("Stacks count in full.", page.Markup);
    }
}
