namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

/// <summary>
/// A line of Client.txt. Lines the recorder has no use for still carry their time, because the recorder needs it to
/// spot a game restart and a log read again from the start.
/// </summary>
/// <param name="Timestamp">Unix milliseconds. The log only records whole seconds.</param>
public record ClientLogEvent(long Timestamp);
