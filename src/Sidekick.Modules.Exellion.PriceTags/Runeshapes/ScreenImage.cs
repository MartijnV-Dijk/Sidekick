namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <param name="Left">Where the image starts on the desktop, in screen pixels.</param>
/// <param name="Top">Where the image starts on the desktop, in screen pixels.</param>
/// <param name="Pixels">Rows from top to bottom, four bytes a pixel: blue, green, red and one unused byte.</param>
public sealed record ScreenImage(int Left, int Top, int Width, int Height, byte[] Pixels)
{
    public const int BytesPerPixel = 4;
}
