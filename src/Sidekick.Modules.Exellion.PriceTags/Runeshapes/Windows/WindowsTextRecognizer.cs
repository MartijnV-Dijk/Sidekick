using System.Runtime.Versioning;
using Sidekick.Common.Platform;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;

/// <summary>
/// Reads text with the recognizer built into Windows, which runs on the PC itself and sends nothing anywhere.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public sealed class WindowsTextRecognizer : ITextRecognizer
{
    private const int Bgra8 = 87;

    private static readonly TimeSpan StatusInterval = TimeSpan.FromMilliseconds(10);

    public async Task<IReadOnlyList<IReadOnlyList<RecognizedWord>>> ReadLinesAsync(ScreenImage image)
    {
        var engine = WinRt.ActivationFactory<WinRt.IOcrEngineStatics>("Windows.Media.Ocr.OcrEngine").TryCreateFromUserProfileLanguages();
        if (engine == null) return [];

        var operation = engine.RecognizeAsync(SoftwareBitmap(image));
        var progress = (WinRt.IAsyncInfo)operation;
        while (progress.GetStatus() == WinRt.AsyncStatus.Started) await Task.Delay(StatusInterval);

        var lines = operation.GetResults().GetLines();
        return Enumerable.Range(0, (int)lines.GetSize()).Select(index => Words(lines.GetAt((uint)index))).ToList();
    }

    private static object SoftwareBitmap(ScreenImage image)
    {
        var buffer = WinRt.ActivationFactory<WinRt.ICryptographicBufferStatics>("Windows.Security.Cryptography.CryptographicBuffer")
            .CreateFromByteArray(image.Pixels.Length, image.Pixels);
        return WinRt.ActivationFactory<WinRt.ISoftwareBitmapStatics>("Windows.Graphics.Imaging.SoftwareBitmap")
            .CreateCopyFromBuffer(buffer, Bgra8, image.Width, image.Height);
    }

    private static List<RecognizedWord> Words(WinRt.IOcrLine line)
    {
        var words = line.GetWords();
        return Enumerable.Range(0, (int)words.GetSize()).Select(index => Word(words.GetAt((uint)index))).ToList();
    }

    private static RecognizedWord Word(WinRt.IOcrWord word)
    {
        var bounds = word.GetBoundingRect();
        return new RecognizedWord(WinRt.TakeString(word.GetText()), bounds.X, bounds.Y, bounds.Width, bounds.Height);
    }
}
