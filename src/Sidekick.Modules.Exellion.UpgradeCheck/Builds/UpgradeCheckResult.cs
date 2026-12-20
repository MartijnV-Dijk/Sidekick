using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Builds;

public sealed record UpgradeCheckResult(PobItemComparison Comparison, PobBuildStatus Build);
