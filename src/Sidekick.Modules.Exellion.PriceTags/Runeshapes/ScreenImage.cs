namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <param name="Left">Where the image starts on the desktop, in screen pixels.</param>
/// <param name="Top">Where the image starts on the desktop, in screen pixels.</param>
/// <param name="Pixels">Rows from top to bottom, four bytes a pixel: blue, green, red and one unused byte.</param>
public sealed record ScreenImage(int Left, int Top, int Width, int Height, byte[] Pixels)
{
    public const int BytesPerPixel = 4;

    public ScreenImage ScaledTo(int height)
    {
        if (height == Height) return this;

        var width = (int)Math.Round((double)Width * height / Height);
        var columns = Samples(Width, width);
        var rows = Samples(Height, height);
        var scaled = new byte[width * height * BytesPerPixel];
        Parallel.For(0, height, row =>
        {
            for (var column = 0; column < width; column++)
            {
                for (var channel = 0; channel < BytesPerPixel; channel++)
                {
                    scaled[(row * width + column) * BytesPerPixel + channel] = (byte)Math.Round(Blend(columns[column], rows[row], channel));
                }
            }
        });
        return new ScreenImage(Left, Top, width, height, scaled);
    }

    private sealed record Sample(int First, double[] Weights);

    /// <summary>
    /// Which source pixels make up each scaled pixel. Shrinking averages all the pixels a scaled one covers, so thin
    /// strokes in small letters survive.
    /// </summary>
    private static Sample[] Samples(int sourceLength, int scaledLength)
    {
        var ratio = (double)sourceLength / scaledLength;
        var reach = Math.Max(1, ratio);
        return Enumerable.Range(0, scaledLength).Select(scaledIndex =>
        {
            var center = (scaledIndex + 0.5) * ratio - 0.5;
            var first = Math.Max(0, (int)Math.Ceiling(center - reach));
            var last = Math.Min(sourceLength - 1, (int)Math.Floor(center + reach));
            var weights = Enumerable.Range(first, last - first + 1).Select(index => 1 - Math.Abs(index - center) / reach).ToArray();
            var total = weights.Sum();
            return new Sample(first, weights.Select(weight => weight / total).ToArray());
        }).ToArray();
    }

    private double Blend(Sample column, Sample row, int channel)
    {
        var blended = 0d;
        for (var rowOffset = 0; rowOffset < row.Weights.Length; rowOffset++)
        {
            for (var columnOffset = 0; columnOffset < column.Weights.Length; columnOffset++)
            {
                var pixel = Pixels[((row.First + rowOffset) * Width + column.First + columnOffset) * BytesPerPixel + channel];
                blended += pixel * row.Weights[rowOffset] * column.Weights[columnOffset];
            }
        }

        return blended;
    }
}
