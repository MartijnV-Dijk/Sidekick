using Avalonia.Threading;
using Sidekick.Common.Initialization;
using Sidekick.Modules.Exellion.PriceTags.Tags;

namespace Sidekick.Modules.Exellion.Overlay.PriceTags;

/// <summary>
/// Shows the price tags in their own window, created the first time a tag is pinned.
/// </summary>
public sealed class PriceTagPresenter(PriceTagBoard board) : IInitializableService, IDisposable
{
    private PriceTagWindow? window;

    public Task Initialize()
    {
        board.Changed += OnChanged;
        return Task.CompletedTask;
    }

    private void OnChanged(IReadOnlyList<PriceTag> tags) => Dispatcher.UIThread.Post(() =>
    {
        if (tags.Count == 0)
        {
            window?.Hide();
            return;
        }

        window ??= new PriceTagWindow();
        window.ShowTags(tags);
    });

    public void Dispose() => board.Changed -= OnChanged;
}
