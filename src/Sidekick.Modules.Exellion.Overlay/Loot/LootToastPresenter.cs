using Avalonia.Threading;
using Sidekick.Common.Initialization;
using Sidekick.Modules.Exellion.MapRuns.Loot;

namespace Sidekick.Modules.Exellion.Overlay.Loot;

/// <summary>
/// Shows the loot toast in its own window, created the first time loot is logged.
/// </summary>
public sealed class LootToastPresenter(LootToast lootToast) : IInitializableService, IDisposable
{
    private LootToastWindow? window;

    public Task Initialize()
    {
        lootToast.Changed += OnChanged;
        return Task.CompletedTask;
    }

    private void OnChanged(LootToastMessage? message) => Dispatcher.UIThread.Post(() =>
    {
        if (message == null)
        {
            window?.Hide();
            return;
        }

        window ??= new LootToastWindow();
        window.ShowMessage(message);
    });

    public void Dispose() => lootToast.Changed -= OnChanged;
}
