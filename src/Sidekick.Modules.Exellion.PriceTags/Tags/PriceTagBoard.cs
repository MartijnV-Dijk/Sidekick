using Sidekick.Common.Initialization;
using Sidekick.Common.Platform;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;

namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <summary>
/// The price tags pinned over the game, a port of Exellion's <c>usePriceTags</c>. The desktop app draws them; this
/// keeps them until Escape in game, an area change, or five minutes without a new tag.
/// </summary>
public sealed class PriceTagBoard(
    TimeProvider timeProvider,
    IInputProvider inputProvider,
    IClientLogFollower clientLogFollower) : IInitializableService, IDisposable
{
    /// <summary>
    /// Tags closer than this belong to the same item, which is how tagging an item again replaces its tag.
    /// </summary>
    private const double SameItemDistance = 24;

    private static readonly TimeSpan ClearWhenIdleAfter = TimeSpan.FromMinutes(5);

    private readonly Lock gate = new();
    private ITimer? idleTimer;

    public IReadOnlyList<PriceTag> Tags { get; private set; } = [];

    /// <summary>
    /// Raised with every tag after one is pinned, and with none when they clear. Raised on a background thread.
    /// </summary>
    public event Action<IReadOnlyList<PriceTag>>? Changed;

    public Task Initialize()
    {
        inputProvider.OnKeyDown += OnKeyDown;
        clientLogFollower.AreaEntered += Clear;
        return Task.CompletedTask;
    }

    public void Pin(PriceTag tag) => Show(tags => [.. tags.Where(existing => !IsSameItem(existing, tag)), tag]);

    /// <summary>
    /// Shows these tags and drops every other one. Tags pinned together never replace each other, however close.
    /// </summary>
    public void PinAll(IReadOnlyList<PriceTag> tags)
    {
        if (tags.Count == 0) Clear();
        else Show(_ => tags);
    }

    private void Show(Func<IReadOnlyList<PriceTag>, IReadOnlyList<PriceTag>> update)
    {
        IReadOnlyList<PriceTag> pinned;
        lock (gate)
        {
            pinned = update(Tags);
            Tags = pinned;
            idleTimer?.Dispose();
            idleTimer = timeProvider.CreateTimer(_ => Clear(), null, ClearWhenIdleAfter, Timeout.InfiniteTimeSpan);
        }

        Changed?.Invoke(pinned);
    }

    public void Clear()
    {
        lock (gate)
        {
            idleTimer?.Dispose();
            idleTimer = null;
            if (Tags.Count == 0) return;

            Tags = [];
        }

        Changed?.Invoke([]);
    }

    private static bool IsSameItem(PriceTag first, PriceTag second) =>
        double.Hypot(first.X - second.X, first.Y - second.Y) <= SameItemDistance;

    /// <summary>
    /// The input provider only reports keys pressed while the game or Sidekick has the focus.
    /// </summary>
    private void OnKeyDown(string keybind)
    {
        if (keybind.Split('+')[^1] == "Esc") Clear();
    }

    public void Dispose()
    {
        inputProvider.OnKeyDown -= OnKeyDown;
        clientLogFollower.AreaEntered -= Clear;
        lock (gate)
        {
            idleTimer?.Dispose();
        }
    }
}
