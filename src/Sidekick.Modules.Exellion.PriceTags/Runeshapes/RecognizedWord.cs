namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// A word read from a <see cref="ScreenImage"/>, with where it stands in that image.
/// </summary>
public sealed record RecognizedWord(string Text, double Left, double Top, double Width, double Height)
{
    public double Right => Left + Width;

    public double Bottom => Top + Height;

    public double CenterY => Top + Height / 2;
}
