using Sidekick.Common.Initialization;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

public interface IClientLogFollower : IInitializableService
{
    /// <summary>
    /// The Client.txt being followed, or null until the game has been seen running once.
    /// </summary>
    string? FollowedPath { get; }

    /// <summary>
    /// Records every run in the whole Client.txt, then keeps following it.
    /// </summary>
    /// <returns>Null when there is no Client.txt to read yet.</returns>
    Task<ClientLogImport?> ImportAsync();

    /// <summary>
    /// Attaches the waystone to the next map run at its monster level or one above, if that run starts within 30 minutes.
    /// </summary>
    void RememberCheckedWaystone(Waystone waystone);

    /// <summary>
    /// Adds the loot to the map run you are in, or to the last one after you returned to the hideout, and saves it.
    /// </summary>
    /// <returns>The run with the loot, or null when no map was entered since Sidekick started.</returns>
    Task<MapRun?> AddLootAsync(LootItem loot);
}
