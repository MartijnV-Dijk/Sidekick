using System.Runtime.Versioning;
using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Common.Platform;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

/// <summary>
/// Reads the real window from picture to tags, also resized to what games of other heights would show.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public class ExampleWindowTests
{
    [TextRecognitionTheory]
    [InlineData(1080)]
    [InlineData(1200)]
    [InlineData(1440)]
    [InlineData(1600)]
    [InlineData(2160)]
    public async Task PricesEveryRewardInTheRealWindow(int gameHeight)
    {
        using var setup = new RuneshapeTaggerSetup(new WindowsTextRecognizer(NullLogger<WindowsTextRecognizer>.Instance), RealItems.Read());
        var example = ExampleWindow.Load();
        var picture = example.ScaledTo(example.Height * gameHeight / ExampleWindow.GameHeight);
        setup.Shows(picture);
        setup.Prices("Chilling Flux", 3);
        setup.Prices("Lesser Adept Rune", 2);
        setup.Prices("Armourer's Scrap", 0.01);

        await setup.Tagger.PinAsync();

        Assert.Equal(
            [("Chilling Flux", 3, "3.00\u00a0div"), ("Lesser Adept Rune", 2, "2.00\u00a0div"), ("Lesser Glacial Rune", null, "no price"), ("Armourer's Scrap", 0.02, "2.0\u00a0c")],
            setup.Board.Tags.Select(tag => (tag.Name, tag.Divines, tag.Text)));
        Assert.All(setup.Board.Tags, tag => Assert.Equal(picture.Width, tag.X));
        int[] textCenters = [283, 340, 401, 466];
        Assert.All(setup.Board.Tags.Zip(textCenters), row => Assert.InRange(row.First.Y * ExampleWindow.GameHeight / gameHeight, row.Second - 5, row.Second + 5));
    }
}
