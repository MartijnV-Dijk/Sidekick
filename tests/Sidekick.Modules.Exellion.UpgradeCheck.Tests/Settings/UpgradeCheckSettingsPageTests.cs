using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Common.Settings;
using Sidekick.Common.Ui.App;
using Sidekick.Common.Ui.Menu;
using Sidekick.Common.Ui.Navigation;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Settings;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Settings;

public class UpgradeCheckSettingsPageTests
{
    [Fact]
    public void HoldsTheBuildFileSetting()
    {
        using var context = new ComponentTestContext();
        context.Services.AddSingleton(Mock.Of<ISettingsService>());
        context.ComponentFactories.AddStub<SidekickSettingsMenu>();
        context.ComponentFactories.AddStub<NavigationSidebar>();
        context.ComponentFactories.AddStub<AppUpdate>();

        var page = context.RenderComponent<UpgradeCheckSettingsPage>();

        Assert.Contains("Upgrade check", page.Query("legend").ReadableText());
        Assert.Contains("Path of Building build file", page.Query("label").ReadableText());
    }
}
