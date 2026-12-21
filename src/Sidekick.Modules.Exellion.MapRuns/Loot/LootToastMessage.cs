namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <param name="IsWarning">Shown in amber: nothing was logged, or the item has no price.</param>
public sealed record LootToastMessage(string Text, bool IsWarning);
