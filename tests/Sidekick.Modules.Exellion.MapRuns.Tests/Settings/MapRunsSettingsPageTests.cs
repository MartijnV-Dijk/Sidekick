using Bunit;
using Bunit.TestDoubles;
using Sidekick.Common.Ui.App;
using Sidekick.Common.Ui.Menu;
using Sidekick.Common.Ui.Navigation;
using Sidekick.Modules.Exellion.MapRuns.Settings;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Settings;

public class MapRunsSettingsPageTests
{
    [Fact]
    public void HoldsTheImport()
    {
        using var context = new ComponentTestContext();
        context.ComponentFactories.AddStub<SidekickSettingsMenu>();
        context.ComponentFactories.AddStub<NavigationSidebar>();
        context.ComponentFactories.AddStub<AppUpdate>();
        context.ComponentFactories.AddStub<ClientLogImporter>();

        var page = context.RenderComponent<MapRunsSettingsPage>();

        Assert.Contains("Map runs", page.Query("legend").ReadableText());
        Assert.Single(page.FindComponents<Stub<ClientLogImporter>>());
    }
}
