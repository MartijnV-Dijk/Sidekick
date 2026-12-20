namespace Sidekick.Modules.Exellion.MapRuns.Tests;

internal static class TestTimeZones
{
    /// <summary>
    /// The zone the sample log was played in, so its times read the same on any machine.
    /// </summary>
    public static TimeZoneInfo Amsterdam { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");
}
