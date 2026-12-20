using Sidekick.Modules.Exellion.UpgradeCheck.Builds;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Overlay;

public sealed record UpgradeCheckState(UpgradeCheckStatus Status, UpgradeCheckResult? Result = null, string? Error = null)
{
    public static UpgradeCheckState Idle { get; } = new(UpgradeCheckStatus.Idle);

    public static UpgradeCheckState NoBuild { get; } = new(UpgradeCheckStatus.NoBuild);

    public static UpgradeCheckState Checking { get; } = new(UpgradeCheckStatus.Checking);

    public static UpgradeCheckState Done(UpgradeCheckResult result) => new(UpgradeCheckStatus.Done, result);

    public static UpgradeCheckState Failed(string error) => new(UpgradeCheckStatus.Failed, Error: error);
}
