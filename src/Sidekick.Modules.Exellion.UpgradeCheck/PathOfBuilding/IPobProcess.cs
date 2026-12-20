namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

/// <summary>
/// The worker's stdin and stdout, kept apart from the process so the protocol can be tested without Path of Building.
/// </summary>
public interface IPobProcess : IDisposable
{
    /// <summary>
    /// Returns null once the process has exited.
    /// </summary>
    Task<string?> ReadLineAsync(CancellationToken cancellationToken);

    Task WriteLineAsync(string line);
}
