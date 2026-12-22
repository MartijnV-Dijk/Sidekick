using Bunit;
using Bunit.TestDoubles;
using Sidekick.Common.Ui.App;
using Sidekick.Common.Ui.Menu;
using Sidekick.Common.Ui.Navigation;
using Sidekick.Common.Ui.Settings;
using Sidekick.Modules.Exellion.PriceTags.Settings;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Settings;

public class PriceTagsSettingsPageTests
{
    [Fact]
    public void LetsBothHotkeysBeChanged()
    {
        using var context = new ComponentTestContext();
        context.ComponentFactories.AddStub<SidekickSettingsMenu>();
        context.ComponentFactories.AddStub<NavigationSidebar>();
        context.ComponentFactories.AddStub<AppUpdate>();
        context.ComponentFactories.AddStub<SettingKeybindEditor>();

        var page = context.RenderComponent<PriceTagsSettingsPage>();

        Assert.Contains("Price tags", page.Query("legend").ReadableText());
        string[] hotkeys = OperatingSystem.IsWindows()
            ? [PriceTagSettingKeys.KeyPinPriceTag, PriceTagSettingKeys.KeyPriceRuneshapes]
            : [PriceTagSettingKeys.KeyPinPriceTag];
        Assert.Equal(hotkeys, page.FindComponents<Stub<SettingKeybindEditor>>().Select(editor => editor.Instance.Parameters.Get(parameter => parameter.SettingKey)));
        Assert.Contains("A mouse side button works too.", page.Markup);
    }
}
