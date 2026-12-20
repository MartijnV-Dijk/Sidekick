using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Sidekick.Common;
using Sidekick.Common.Ui.Sections;
using Sidekick.Common.Ui.Utilities;
using Sidekick.Common.Ui.Views;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests;

/// <summary>
/// The services Sidekick's shared components need, with English strings from the module's resources.
/// </summary>
internal sealed class ComponentTestContext : TestContext
{
    public ComponentTestContext()
    {
        Services.AddLocalization();
        Services.AddSingleton(Options.Create(new SidekickConfiguration { ApplicationType = SidekickApplicationType.Test }));
        Services.AddSingleton(new CurrentView(Mock.Of<IViewLocator>()));
        Services.AddSingleton(TimeProvider.System);
        Services.AddSingleton<SafeJsRuntime>();
        Services.AddSingleton<SectionService>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }
}
