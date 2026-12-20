using Sidekick.Game.Parser.Items;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Verdicts;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Overlay;

/// <summary>
/// One comparison per price checked item, shared by the overlay's tab label and its result panel.
/// </summary>
public sealed class UpgradeCheckSession(IUpgradeChecker upgradeChecker)
{
    private Guid? checkedItemId;
    private string? checkedItemText;

    public UpgradeCheckState State { get; private set; } = UpgradeCheckState.Idle;

    public event Action? StateChanged;

    /// <summary>
    /// The verdict of the slot that gains the most, which is the one the player would put the item in.
    /// </summary>
    public UpgradeVerdict? BestVerdict => State.Result?.Comparison.Slots
        .Select(slot => SlotSummarizer.Summarize(slot).Verdict)
        .OrderBy(VerdictRank)
        .Cast<UpgradeVerdict?>()
        .FirstOrDefault();

    public Task CheckAsync(Item item)
    {
        if (item.Id == checkedItemId) return Task.CompletedTask;

        checkedItemId = item.Id;
        checkedItemText = item.Text.Text;
        if (!upgradeChecker.HasBuildFile)
        {
            SetState(UpgradeCheckState.NoBuild);
            return Task.CompletedTask;
        }

        var itemText = checkedItemText;
        return RunAsync(() => upgradeChecker.CompareAsync(itemText));
    }

    public Task EquipAsync(string slot)
    {
        if (checkedItemText is not { } itemText) return Task.CompletedTask;
        return RunAsync(() => upgradeChecker.EquipAndCompareAsync(itemText, slot));
    }

    public Task ReloadBuildAsync()
    {
        if (checkedItemText is not { } itemText) return Task.CompletedTask;
        return RunAsync(() => upgradeChecker.ReloadAndCompareAsync(itemText));
    }

    private async Task RunAsync(Func<Task<UpgradeCheckResult>> check)
    {
        var requestedFor = checkedItemId;
        SetState(UpgradeCheckState.Checking);

        UpgradeCheckState outcome;
        try
        {
            outcome = UpgradeCheckState.Done(await check());
        }
        catch (Exception exception)
        {
            outcome = UpgradeCheckState.Failed(exception.Message);
        }

        if (requestedFor == checkedItemId) SetState(outcome);
    }

    private void SetState(UpgradeCheckState state)
    {
        State = state;
        StateChanged?.Invoke();
    }

    private static int VerdictRank(UpgradeVerdict verdict) => verdict switch
    {
        UpgradeVerdict.Upgrade => 0,
        UpgradeVerdict.TradeOff => 1,
        UpgradeVerdict.NoChange => 2,
        _ => 3,
    };
}
