using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Loot;

public sealed class LootToastTests : IDisposable
{
    private static readonly LootToastMessage Added = new("Divine Orb added to Augury: 1.00 div", IsWarning: false);

    private readonly ManualTimeProvider clock = new();
    private readonly LootToast toast;
    private readonly List<LootToastMessage?> changes = [];

    public LootToastTests()
    {
        toast = new LootToast(clock);
        toast.Changed += changes.Add;
    }

    public void Dispose() => toast.Dispose();

    [Fact]
    public void ShowsNothingUntilLootIsAdded() => Assert.Null(toast.Message);

    [Fact]
    public void ShowsTheConfirmation()
    {
        toast.Show(Added);

        Assert.Equal(Added, toast.Message);
        Assert.Equal([Added], changes);
    }

    [Fact]
    public void GoesAwayAfterThreeSeconds()
    {
        toast.Show(Added);

        clock.Advance(TimeSpan.FromSeconds(3));

        Assert.Null(toast.Message);
        Assert.Equal([Added, null], changes);
    }

    [Fact]
    public void StaysThreeSecondsAfterTheLatestMessage()
    {
        var noRun = new LootToastMessage("No map run yet", IsWarning: true);
        toast.Show(Added);
        clock.Advance(TimeSpan.FromSeconds(2));
        toast.Show(noRun);

        clock.Advance(TimeSpan.FromSeconds(2));
        Assert.Equal(noRun, toast.Message);

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Null(toast.Message);
    }
}
