using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Platform;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;

/// <summary>
/// Reads text with the recognizer built into Windows, which runs on the PC itself and sends nothing anywhere.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public sealed class WindowsTextRecognizer(ILogger<WindowsTextRecognizer> logger) : ITextRecognizer
{
    private const int Bgra8 = 87;

    private static readonly TimeSpan StatusInterval = TimeSpan.FromMilliseconds(10);

    public async Task<IReadOnlyList<RecognizedWord>> ReadWordsAsync(ScreenImage image)
    {
        var engine = CreateEngine();
        if (engine == null)
        {
            logger.LogWarning("[RuneshapePrices] Windows can't recognize text in any of the languages set up on this PC.");
            return [];
        }

        var operation = engine.RecognizeAsync(SoftwareBitmap(image));
        var progress = (WinRt.IAsyncInfo)operation;
        while (progress.GetStatus() == WinRt.AsyncStatus.Started) await Task.Delay(StatusInterval);

        var lines = operation.GetResults().GetLines();
        return Enumerable.Range(0, (int)lines.GetSize()).SelectMany(index => Words(lines.GetAt((uint)index))).ToList();
    }

    /// <summary>
    /// Null when no language of the Windows user has text recognition installed.
    /// </summary>
    internal static WinRt.IOcrEngine? CreateEngine() =>
        WinRt.ActivationFactory<WinRt.IOcrEngineStatics>("Windows.Media.Ocr.OcrEngine").TryCreateFromUserProfileLanguages();

    private static object SoftwareBitmap(ScreenImage image)
    {
        var buffer = WinRt.ActivationFactory<WinRt.ICryptographicBufferStatics>("Windows.Security.Cryptography.CryptographicBuffer")
            .CreateFromByteArray(image.Pixels.Length, image.Pixels);
        return WinRt.ActivationFactory<WinRt.ISoftwareBitmapStatics>("Windows.Graphics.Imaging.SoftwareBitmap")
            .CreateCopyFromBuffer(buffer, Bgra8, image.Width, image.Height);
    }

    private static IEnumerable<RecognizedWord> Words(WinRt.IOcrLine line)
    {
        var words = line.GetWords();
        return Enumerable.Range(0, (int)words.GetSize()).Select(index => Word(words.GetAt((uint)index)));
    }

    private static RecognizedWord Word(WinRt.IOcrWord word)
    {
        var bounds = word.GetBoundingRect();
        return new RecognizedWord(WinRt.TakeString(word.GetText()), bounds.X, bounds.Y, bounds.Width, bounds.Height);
    }
}
