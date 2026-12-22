using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

public class ScreenImageTests
{
    private static ScreenImage Gray(int width, int height, params byte[] shades) =>
        new(5, 7, width, height, shades.SelectMany(shade => new[] { shade, shade, shade, shade }).ToArray());

    [Theory]
    [InlineData(2)]
    [InlineData(8)]
    public void KeepsPositionAndShapeWhenScaled(int height)
    {
        var scaled = Gray(8, 4, Enumerable.Repeat((byte)90, 32).ToArray()).ScaledTo(height);

        Assert.Equal((5, 7, height * 2, height), (scaled.Left, scaled.Top, scaled.Width, scaled.Height));
        Assert.All(scaled.Pixels, shade => Assert.Equal(90, shade));
    }

    [Fact]
    public void BlendsNeighboursWhenEnlarged()
    {
        var shades = Gray(2, 1, 0, 200).ScaledTo(2).Pixels.Where((_, index) => index % ScreenImage.BytesPerPixel == 0).Take(4);

        Assert.Equal([0, 50, 150, 200], shades);
    }

    [Fact]
    public void AveragesThePixelsItShrinks()
    {
        var shrunk = Gray(2, 2, 0, 200, 200, 0).ScaledTo(1);

        Assert.All(shrunk.Pixels, shade => Assert.Equal(100, shade));
    }
}
