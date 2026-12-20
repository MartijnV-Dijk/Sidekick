namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

public sealed record AfkChanged(long Timestamp, bool IsAfk) : ClientLogEvent(Timestamp);
