using Moq;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

public sealed class PriceRuneshapesKeybindHandlerTests : IDisposable
{
    private readonly RuneshapeTaggerSetup setup = new(Mock.Of<ITextRecognizer>(), []);
    private readonly Mock<ISettingsService> settings = new();
    private readonly Mock<IProcessProvider> process = new();
    private readonly PriceRuneshapesKeybindHandler handler;

    public PriceRuneshapesKeybindHandlerTests() => handler = new PriceRuneshapesKeybindHandler(settings.Object, process.Object, setup.Tagger);

    public void Dispose()
    {
        handler.Dispose();
        setup.Dispose();
    }

    [Fact]
    public async Task ListensToTheHotkeyFromTheSettings()
    {
        settings.Setup(x => x.GetStringAsync(PriceTagSettingKeys.KeyPriceRuneshapes)).ReturnsAsync("Mouse4");

        await handler.Initialize();

        Assert.Equal(["Mouse4"], handler.Keybinds);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlyWorksWhileTheGameHasTheFocus(bool isFocused)
    {
        process.Setup(x => x.IsPathOfExileInFocus).Returns(isFocused);

        Assert.Equal(isFocused, handler.IsValid("Alt+E"));
    }

    [Fact]
    public async Task CapturesTheGameOnlyWhenPressed()
    {
        setup.Screen.VerifyNoOtherCalls();

        await handler.Execute("Alt+E");

        setup.Screen.Verify(screen => screen.CaptureTopLeft(It.IsAny<double>(), It.IsAny<double>()), Times.Once);
    }
}
