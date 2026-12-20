namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

public sealed record GameStarted(long Timestamp) : ClientLogEvent(Timestamp);
