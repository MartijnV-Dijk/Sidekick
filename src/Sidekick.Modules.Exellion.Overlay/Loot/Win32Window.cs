using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia;

namespace Sidekick.Modules.Exellion.Overlay.Loot;

[SupportedOSPlatform("windows")]
internal static class Win32Window
{
    private const int ExtendedStyleIndex = -20;
    private const long Transparent = 0x20;
    private const long ToolWindow = 0x80;
    private const long Layered = 0x80000;
    private const long NoActivate = 0x8000000;
    private const uint UseAlpha = 0x2;
    private const byte Opaque = 255;

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern nint GetWindowLongPtr(nint window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern nint SetWindowLongPtr(nint window, int index, nint value);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetLayeredWindowAttributes(nint window, uint colorKey, byte alpha, uint flags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out Point point);

    /// <summary>
    /// Windows passes clicks through a window only when it is both layered and transparent. A window made layered after
    /// it was created stays invisible until its opacity is set.
    /// </summary>
    public static void MakeClickThrough(nint window)
    {
        var style = GetWindowLongPtr(window, ExtendedStyleIndex);
        SetWindowLongPtr(window, ExtendedStyleIndex, (nint)(style | Transparent | Layered | NoActivate | ToolWindow));
        SetLayeredWindowAttributes(window, 0, Opaque, UseAlpha);
    }

    public static PixelPoint? CursorPosition() => GetCursorPos(out var point) ? new PixelPoint(point.X, point.Y) : null;
}
