using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Path = Avalonia.Controls.Shapes.Path;

namespace Sidekick.Modules.Exellion.Overlay.PriceTags;

/// <summary>
/// Covers the screen of the newest tag and draws every tag on it: just above where the cursor was, like Exellion's
/// price tags, or beside the reward it belongs to. It never takes the focus from the game and, on Windows, lets clicks through to the game.
/// </summary>
public sealed class PriceTagWindow : Window
{
    private const double PointGap = 6;

    private sealed record TierStyle(IBrush Background, IBrush Foreground, IBrush? Ring);

    private static readonly Dictionary<PriceTagTier, TierStyle> TierStyles = new()
    {
        [PriceTagTier.Best] = new(Brush.Parse("#facc15"), Brush.Parse("#111827"), Brush.Parse("#fef08a")),
        [PriceTagTier.High] = new(Brush.Parse("#a16207"), Brush.Parse("#f3f4f6"), null),
        [PriceTagTier.Normal] = new(Brush.Parse("#1f2937"), Brush.Parse("#e5e7eb"), null),
        [PriceTagTier.Unpriced] = new(Brush.Parse("#111827"), Brush.Parse("#6b7280"), null),
    };

    private static readonly Geometry Crown = Geometry.Parse("M0,10 L1,2 L4.5,6 L7,0 L9.5,6 L13,2 L14,10 Z");

    private static readonly BoxShadows Shadow = BoxShadows.Parse("0 4 8 0 #66000000");

    private readonly Canvas canvas = new();

    public PriceTagWindow()
    {
        Title = "Sidekick";
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        CanResize = false;
        Focusable = false;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        Content = canvas;

        Opened += (_, _) => MakeClickThrough();
    }

    public void ShowTags(IReadOnlyList<PriceTag> tags)
    {
        var newest = tags[^1];
        var screen = Screens.ScreenFromPoint(new PixelPoint(newest.X, newest.Y)) ?? Screens.Primary;
        if (screen == null) return;

        var bounds = screen.Bounds;
        var scaling = screen.Scaling;
        Position = bounds.Position;
        Width = bounds.Width / scaling;
        Height = bounds.Height / scaling;

        canvas.Children.Clear();
        foreach (var ranked in PriceTagRanking.Rank(tags))
        {
            var label = Label(ranked);
            label.Measure(Size.Infinity);
            var position = LabelPosition(ranked.Tag.Placement, new Point((ranked.Tag.X - bounds.X) / scaling, (ranked.Tag.Y - bounds.Y) / scaling), label.DesiredSize);
            Canvas.SetLeft(label, position.X);
            Canvas.SetTop(label, position.Y);
            canvas.Children.Add(label);
        }

        if (!IsVisible) Show();
    }

    private static Point LabelPosition(PriceTagPlacement placement, Point point, Size label) => placement switch
    {
        PriceTagPlacement.RightOfPoint => new Point(point.X + PointGap, point.Y - label.Height / 2),
        _ => new Point(point.X - label.Width / 2, point.Y - PointGap - label.Height),
    };

    private static Border Label(RankedPriceTag ranked)
    {
        var style = TierStyles[ranked.Tier];
        var text = new TextBlock
        {
            Text = ranked.Tag.Text,
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            Foreground = style.Foreground,
            VerticalAlignment = VerticalAlignment.Center,
        };

        return new Border
        {
            Background = style.Background,
            BorderBrush = style.Ring,
            BorderThickness = new Thickness(style.Ring == null ? 0 : 2),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(6, 2),
            BoxShadow = Shadow,
            Child = ranked.Tier == PriceTagTier.Best
                ? new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 4,
                    Children =
                    {
                        new Path { Data = Crown, Fill = style.Foreground, Width = 13, Height = 10, Stretch = Stretch.Uniform, VerticalAlignment = VerticalAlignment.Center },
                        text,
                    },
                }
                : text,
        };
    }

    private void MakeClickThrough()
    {
        if (OperatingSystem.IsWindows() && TryGetPlatformHandle() is { } handle) Win32Window.MakeClickThrough(handle.Handle);
    }
}
