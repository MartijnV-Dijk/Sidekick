namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

public sealed record LevelReached(long Timestamp, string CharacterName) : ClientLogEvent(Timestamp);
