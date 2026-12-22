namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

public interface IGameScreen
{
    /// <summary>
    /// Takes one picture of the top left corner of the focused game window. It is only kept in memory. The game sizes
    /// its interface by the height of its window, so the corner is measured in that too.
    /// </summary>
    /// <param name="widthShare">The width to capture, as a share of the window's height.</param>
    /// <param name="heightShare">The height to capture, as a share of the window's height.</param>
    /// <returns>Null when the window can't be captured.</returns>
    ScreenImage? CaptureTopLeft(double widthShare, double heightShare);
}
