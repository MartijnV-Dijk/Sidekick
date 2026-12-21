namespace Sidekick.Modules.Exellion.MapRuns.Tests;

/// <summary>
/// A clock that only moves when a test moves it, firing the timers that come due on the way.
/// </summary>
internal sealed class ManualTimeProvider : TimeProvider
{
    private readonly List<ManualTimer> timers = [];
    private DateTimeOffset now = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => now;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(() => callback(state), now + dueTime);
        timers.Add(timer);
        return timer;
    }

    public void Advance(TimeSpan duration)
    {
        now += duration;
        foreach (var timer in timers.Where(timer => !timer.IsStopped && timer.DueAt <= now).ToList())
        {
            timer.Fire();
        }
    }

    private sealed class ManualTimer(Action fire, DateTimeOffset dueAt) : ITimer
    {
        public DateTimeOffset DueAt => dueAt;

        public bool IsStopped { get; private set; }

        public void Fire()
        {
            IsStopped = true;
            fire();
        }

        public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();

        public void Dispose() => IsStopped = true;

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
