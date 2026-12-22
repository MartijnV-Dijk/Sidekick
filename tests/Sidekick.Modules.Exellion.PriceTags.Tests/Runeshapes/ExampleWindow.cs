using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

/// <summary>
/// A real Runeshape Combinations window from a 3440 x 1440 game, cut to the part the hotkey captures. The strip above
/// the window is blacked out.
/// </summary>
internal static class ExampleWindow
{
    private const int SignatureLength = 8;
    private const int BytesPerPngPixel = 3;

    public const int GameHeight = 1440;

    public static ScreenImage Load()
    {
        using var stream = typeof(ExampleWindow).Assembly.GetManifestResourceStream("runeshape-combinations.png")!;
        using var file = new MemoryStream();
        stream.CopyTo(file);
        return Decode(file.ToArray());
    }

    /// <summary>
    /// Reads only what the example uses: a PNG with 8 bits a color, no transparency and no interlacing.
    /// </summary>
    private static ScreenImage Decode(byte[] file)
    {
        int width = 0, height = 0;
        using var compressed = new MemoryStream();
        for (var position = SignatureLength; position < file.Length;)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(file.AsSpan(position));
            var content = file.AsSpan(position + 8, length);
            switch (Encoding.ASCII.GetString(file, position + 4, 4))
            {
                case "IHDR":
                    width = BinaryPrimitives.ReadInt32BigEndian(content);
                    height = BinaryPrimitives.ReadInt32BigEndian(content[4..]);
                    break;
                case "IDAT":
                    compressed.Write(content);
                    break;
            }

            position += length + 12;
        }

        compressed.Position = 0;
        using var rows = new ZLibStream(compressed, CompressionMode.Decompress);
        var pixels = new byte[width * height * ScreenImage.BytesPerPixel];
        var previous = new byte[width * BytesPerPngPixel];
        for (var row = 0; row < height; row++)
        {
            var filter = rows.ReadByte();
            var current = new byte[previous.Length];
            rows.ReadExactly(current);
            Unfilter(filter, current, previous);
            for (var column = 0; column < width; column++)
            {
                var target = (row * width + column) * ScreenImage.BytesPerPixel;
                pixels[target] = current[column * BytesPerPngPixel + 2];
                pixels[target + 1] = current[column * BytesPerPngPixel + 1];
                pixels[target + 2] = current[column * BytesPerPngPixel];
            }

            previous = current;
        }

        return new ScreenImage(0, 0, width, height, pixels);
    }

    private static void Unfilter(int filter, byte[] current, byte[] previous)
    {
        for (var index = 0; index < current.Length; index++)
        {
            var left = index < BytesPerPngPixel ? 0 : current[index - BytesPerPngPixel];
            var above = previous[index];
            var aboveLeft = index < BytesPerPngPixel ? 0 : previous[index - BytesPerPngPixel];
            current[index] += (byte)(filter switch
            {
                1 => left,
                2 => above,
                3 => (left + above) / 2,
                4 => Closest(left, above, aboveLeft),
                _ => 0,
            });
        }
    }

    private static int Closest(int left, int above, int aboveLeft)
    {
        var estimate = left + above - aboveLeft;
        return new[] { left, above, aboveLeft }.MinBy(value => Math.Abs(estimate - value));
    }
}
