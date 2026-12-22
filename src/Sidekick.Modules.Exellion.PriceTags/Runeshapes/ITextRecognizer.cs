namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

public interface ITextRecognizer
{
    /// <returns>Every word in the image, or none when this PC cannot recognize text.</returns>
    Task<IReadOnlyList<RecognizedWord>> ReadWordsAsync(ScreenImage image);
}
