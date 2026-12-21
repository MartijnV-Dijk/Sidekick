namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <summary>
/// The short confirmation shown over the game after logging loot, a port of Exellion's loot toast. The desktop app
/// draws it; this keeps what it shows and hides it after a few seconds.
/// </summary>
public sealed class LootToast(TimeProvider timeProvider) : IDisposable
{
    private static readonly TimeSpan VisibleFor = TimeSpan.FromSeconds(3);

    private readonly Lock gate = new();
    private ITimer? hideTimer;

    /// <summary>
    /// What the toast shows now, or null while it is hidden.
    /// </summary>
    public LootToastMessage? Message { get; private set; }

    /// <summary>
    /// Raised with the new message, or with null when the toast hides. Raised on a background thread.
    /// </summary>
    public event Action<LootToastMessage?>? Changed;

    /// <summary>
    /// Replaces what the toast shows and starts its three seconds again.
    /// </summary>
    public void Show(LootToastMessage message)
    {
        lock (gate)
        {
            Message = message;
            hideTimer?.Dispose();
            hideTimer = timeProvider.CreateTimer(_ => Hide(message), null, VisibleFor, Timeout.InfiniteTimeSpan);
        }

        Changed?.Invoke(message);
    }

    /// <summary>
    /// A newer message keeps showing, even when the timer of an older one fires before it was stopped.
    /// </summary>
    private void Hide(LootToastMessage shownMessage)
    {
        lock (gate)
        {
            if (!ReferenceEquals(Message, shownMessage)) return;

            Message = null;
        }

        Changed?.Invoke(null);
    }

    public void Dispose()
    {
        lock (gate)
        {
            hideTimer?.Dispose();
        }
    }
}
