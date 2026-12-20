using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.Testing;
using Sidekick.Modules.Exellion.UpgradeCheck.Settings;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Settings;

public class PobBuildFileEditorTests
{
    private readonly Mock<ISettingsService> settings = new();

    private IRenderedComponent<PobBuildFileEditor> RenderEditor(ComponentTestContext context, string? savedPath)
    {
        settings.Setup(x => x.GetStringAsync(UpgradeCheckSettingKeys.PobBuildPath)).ReturnsAsync(savedPath);
        context.Services.AddSingleton(settings.Object);
        return context.RenderComponent<PobBuildFileEditor>();
    }

    [Fact]
    public void ShowsTheSavedPath()
    {
        using var context = new ComponentTestContext();

        var editor = RenderEditor(context, @"C:\Builds\Monk.xml");

        Assert.Equal(@"C:\Builds\Monk.xml", editor.Query("input").GetAttribute("value"));
    }

    [Fact]
    public void SavesAPathPastedWithQuotes()
    {
        using var context = new ComponentTestContext();
        var editor = RenderEditor(context, null);

        editor.Query("input").Change("  \"C:\\Builds\\Monk.xml\"  ");

        settings.Verify(x => x.SetAsync(UpgradeCheckSettingKeys.PobBuildPath, @"C:\Builds\Monk.xml"));
    }

    [Fact]
    public void ClearingTheFieldRemovesTheBuild()
    {
        using var context = new ComponentTestContext();
        var editor = RenderEditor(context, @"C:\Builds\Monk.xml");

        editor.Query("input").Change("");

        settings.Verify(x => x.SetAsync(UpgradeCheckSettingKeys.PobBuildPath, null));
    }
}
