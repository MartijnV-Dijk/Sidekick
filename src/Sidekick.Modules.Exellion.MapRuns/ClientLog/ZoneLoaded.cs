namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

public sealed record ZoneLoaded(long Timestamp, string AreaId, int AreaLevel, long Seed) : ClientLogEvent(Timestamp);
