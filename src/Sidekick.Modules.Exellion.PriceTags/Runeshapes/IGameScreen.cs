namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

public interface IGameScreen
{
    /// <summary>
    /// Takes one picture of the focused game window. It is only kept in memory.
    /// </summary>
    /// <returns>Null when the window can't be captured.</returns>
    ScreenImage? Capture();
}
