namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

public interface ITextRecognizer
{
    /// <returns>The words line by line, or none when this PC cannot recognize text.</returns>
    Task<IReadOnlyList<IReadOnlyList<RecognizedWord>>> ReadLinesAsync(ScreenImage image);
}
