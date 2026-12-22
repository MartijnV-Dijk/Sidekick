using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Sidekick.Common.Platform;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;

/// <summary>
/// Copies the pixels Windows shows for the focused window. The game itself is never touched.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public sealed class WindowsGameScreen : IGameScreen
{
    private const uint SourceCopy = 0x00CC0020;
    private const ushort BitsPerPixel = 32;

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public int Size;
        public int Width;
        public int Height;
        public ushort Planes;
        public ushort BitCount;
        public uint Compression;
        public uint ImageSize;
        public int HorizontalResolution;
        public int VerticalResolution;
        public uint ColorsUsed;
        public uint ColorsImportant;
    }

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetClientRect(nint window, out Rect rect);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ClientToScreen(nint window, ref Point point);

    [DllImport("user32.dll")]
    private static extern nint GetDC(nint window);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(nint window, nint deviceContext);

    [DllImport("gdi32.dll")]
    private static extern nint CreateCompatibleDC(nint deviceContext);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeleteDC(nint deviceContext);

    [DllImport("gdi32.dll")]
    private static extern nint CreateDIBSection(nint deviceContext, in BitmapInfoHeader header, uint usage, out nint pixels, nint section, uint offset);

    [DllImport("gdi32.dll")]
    private static extern nint SelectObject(nint deviceContext, nint graphicsObject);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeleteObject(nint graphicsObject);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool BitBlt(nint target, int targetX, int targetY, int width, int height, nint source, int sourceX, int sourceY, uint operation);

    [DllImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GdiFlush();

    public ScreenImage? CaptureTopLeft(double widthShare, double heightShare) => CaptureTopLeft(GetForegroundWindow(), widthShare, heightShare);

    internal static ScreenImage? CaptureTopLeft(nint window, double widthShare, double heightShare)
    {
        var origin = new Point();
        if (!GetClientRect(window, out var client) || !ClientToScreen(window, ref origin)) return null;

        var width = Math.Min(client.Right, (int)(client.Bottom * widthShare));
        var height = Math.Min(client.Bottom, (int)(client.Bottom * heightShare));
        if (width <= 0 || height <= 0) return null;

        var pixels = CopyScreen(origin, width, height);
        return pixels == null ? null : new ScreenImage(origin.X, origin.Y, width, height, pixels);
    }

    private static byte[]? CopyScreen(Point origin, int width, int height)
    {
        var header = new BitmapInfoHeader
        {
            Size = Marshal.SizeOf<BitmapInfoHeader>(),
            Width = width,
            // A negative height stores the rows from top to bottom.
            Height = -height,
            Planes = 1,
            BitCount = BitsPerPixel,
        };

        var screen = GetDC(0);
        var memory = CreateCompatibleDC(screen);
        var bitmap = CreateDIBSection(memory, header, 0, out var bitmapPixels, 0, 0);
        try
        {
            if (bitmap == 0) return null;

            var previousBitmap = SelectObject(memory, bitmap);
            var isCopied = BitBlt(memory, 0, 0, width, height, screen, origin.X, origin.Y, SourceCopy);
            GdiFlush();
            SelectObject(memory, previousBitmap);
            if (!isCopied) return null;

            var pixels = new byte[width * height * ScreenImage.BytesPerPixel];
            Marshal.Copy(bitmapPixels, pixels, 0, pixels.Length);
            return pixels;
        }
        finally
        {
            DeleteObject(bitmap);
            DeleteDC(memory);
            _ = ReleaseDC(0, screen);
        }
    }
}
