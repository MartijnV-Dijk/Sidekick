namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

/// <summary>
/// Anyone in the area being slain, party members included, as Exellion counts it.
/// </summary>
public sealed record PlayerSlain(long Timestamp) : ClientLogEvent(Timestamp);
