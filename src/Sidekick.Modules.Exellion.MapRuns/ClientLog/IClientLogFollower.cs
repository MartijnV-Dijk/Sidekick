using Sidekick.Common.Initialization;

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
}
