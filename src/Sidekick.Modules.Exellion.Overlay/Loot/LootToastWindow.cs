using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Sidekick.Modules.Exellion.MapRuns.Loot;

namespace Sidekick.Modules.Exellion.Overlay.Loot;

/// <summary>
/// A small box low in the middle of the game's screen, like Exellion's toast. It never takes the focus from the game
/// and, on Windows, lets clicks through to the game.
/// </summary>
public sealed class LootToastWindow : Window
{
    /// <summary>
    /// Exellion shows the toast with its bottom a fifth of the screen above the screen's bottom.
    /// </summary>
    private const double BottomOffsetRatio = 0.2;

    private static readonly IBrush NormalBackground = Brush.Parse("#292524");
    private static readonly IBrush WarningBackground = Brush.Parse("#a16207");

    private readonly Border box;
    private readonly TextBlock text;

    public LootToastWindow()
    {
        Title = "Sidekick";
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        SizeToContent = SizeToContent.WidthAndHeight;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        CanResize = false;
        Focusable = false;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];

        text = new TextBlock
        {
            FontSize = 16,
            Foreground = Brush.Parse("#f5f5f4"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        box = new Border
        {
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(16, 8),
            Child = text,
        };
        Content = box;

        Opened += (_, _) => MakeClickThrough();
    }

    public void ShowMessage(LootToastMessage message)
    {
        text.Text = message.Text;
        box.Background = message.IsWarning ? WarningBackground : NormalBackground;
        PlaceOnGameScreen();
        if (!IsVisible) Show();
    }

    /// <summary>
    /// The player hovers the item in the game while pressing the hotkey, so the game is on the screen with the cursor.
    /// </summary>
    private void PlaceOnGameScreen()
    {
        var screen = (OperatingSystem.IsWindows() && Win32Window.CursorPosition() is { } cursor ? Screens.ScreenFromPoint(cursor) : null)
                     ?? Screens.Primary;
        if (screen == null) return;

        box.Measure(Size.Infinity);
        var width = (int)Math.Ceiling(box.DesiredSize.Width * screen.Scaling);
        var height = (int)Math.Ceiling(box.DesiredSize.Height * screen.Scaling);
        var bounds = screen.Bounds;
        Position = new PixelPoint(
            bounds.X + (bounds.Width - width) / 2,
            bounds.Bottom - (int)(bounds.Height * BottomOffsetRatio) - height);
    }

    private void MakeClickThrough()
    {
        if (OperatingSystem.IsWindows() && TryGetPlatformHandle() is { } handle) Win32Window.MakeClickThrough(handle.Handle);
    }
}
