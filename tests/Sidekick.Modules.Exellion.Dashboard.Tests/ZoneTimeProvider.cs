namespace Sidekick.Modules.Exellion.Dashboard.Tests;

/// <summary>
/// Shows times in a fixed zone, so tests read the same on any machine.
/// </summary>
internal sealed class ZoneTimeProvider(TimeZoneInfo zone) : TimeProvider
{
    public static TimeZoneInfo Amsterdam { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");

    public override TimeZoneInfo LocalTimeZone => zone;
}
