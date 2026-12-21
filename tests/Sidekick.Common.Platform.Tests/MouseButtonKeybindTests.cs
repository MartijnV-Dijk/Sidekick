using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SharpHook;
using SharpHook.Data;
using Sidekick.Common.Platform.Input;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public sealed class MouseButtonKeybindTests : IDisposable
{
    private readonly FocusedWindow focus = new();
    private readonly InputProvider input;
    private readonly List<string> pressedKeybinds = [];

    public MouseButtonKeybindTests()
    {
        input = new InputProvider(
            NullLogger<InputProvider>.Instance,
            new ServiceCollection().BuildServiceProvider(),
            focus,
            new UnchangedKeys(),
            Options.Create(new SidekickConfiguration()));
        input.OnKeyDown += pressedKeybinds.Add;
        input.IsRecordingKeybind = true;
    }

    public void Dispose() => input.Dispose();

    private MouseHookEventArgs Press(MouseButton button, EventMask modifiers = EventMask.None)
    {
        var press = new MouseHookEventArgs(new UioHookEvent
        {
            Type = EventType.MousePressed,
            Mask = modifiers,
            Mouse = new MouseEventData { Button = button },
        });
        input.OnMousePressed(null, press);
        return press;
    }

    [Fact]
    public void NamesTheTwoSideButtons()
    {
        Press(MouseButton.Button4);
        Press(MouseButton.Button5);

        Assert.Equal(["Mouse4", "Mouse5"], pressedKeybinds);
    }

    [Fact]
    public void AddsHeldModifierKeysLikeAKeyboardHotkey()
    {
        Press(MouseButton.Button5, EventMask.LeftCtrl | EventMask.LeftShift);
        Press(MouseButton.Button4, EventMask.RightAlt);

        Assert.Equal(["Ctrl+Shift+Mouse5", "Alt+Mouse4"], pressedKeybinds);
    }

    [Fact]
    public void KeepsARecordedSideButtonFromTheWindow()
    {
        var press = Press(MouseButton.Button4);

        Assert.True(press.SuppressEvent);
    }

    [Fact]
    public void IgnoresTheLeftRightAndMiddleButtons()
    {
        var presses = new[] { Press(MouseButton.Button1), Press(MouseButton.Button2), Press(MouseButton.Button3) };

        Assert.Empty(pressedKeybinds);
        Assert.All(presses, press => Assert.False(press.SuppressEvent));
    }

    [Fact]
    public void IgnoresSideButtonsInOtherWindows()
    {
        focus.IsSidekickInFocus = false;

        Press(MouseButton.Button4);

        Assert.Empty(pressedKeybinds);
    }

    private sealed class FocusedWindow : IProcessProvider
    {
        public string? ClientLogPath => null;

        public bool IsPathOfExileInFocus => false;

        public bool IsSidekickInFocus { get; set; } = true;

        public Task Initialize() => Task.CompletedTask;
    }

    private sealed class UnchangedKeys : IHotkeyBlocker
    {
        public IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes) => keyStrokes;
    }
}
