using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.ClientLog;

public class ClientLogParserTests
{
    private const string Prefix = "2026/12/20 01:16:08 655234750 2caa05ff [INFO Client 1308] ";

    private static readonly long Timestamp = new DateTimeOffset(2026, 12, 20, 1, 16, 8, TimeSpan.FromHours(1)).ToUnixTimeMilliseconds();

    private readonly ClientLogParser parser = new(TestTimeZones.Amsterdam);

    [Fact]
    public void ReadsAZoneLoad()
    {
        var logEvent = parser.Parse("2026/12/20 01:16:08 655234750 2caa05ff [DEBUG Client 1308] Generating level 80 area \"MapChannel\" with seed 4292206200");

        Assert.Equal(new ZoneLoaded(Timestamp, "MapChannel", 80, 4292206200), logEvent);
    }

    [Fact]
    public void ReadsTheGameStarting()
    {
        Assert.Equal(new GameStarted(Timestamp), parser.Parse(Prefix + "[STARTUP] Game Start"));
    }

    [Fact]
    public void ReadsAfkGoingOnAndOff()
    {
        Assert.Equal(new AfkChanged(Timestamp, true), parser.Parse(Prefix + ": AFK mode is now ON. Autoreply \"This player is AFK.\""));
        Assert.Equal(new AfkChanged(Timestamp, false), parser.Parse(Prefix + ": AFK mode is now OFF."));
    }

    [Fact]
    public void ReadsTheCharacterFromALevelUp()
    {
        Assert.Equal(new LevelReached(Timestamp, "TestShadow"), parser.Parse(Prefix + ": TestShadow (Assassin) is now level 95"));
    }

    [Fact]
    public void ReadsADeath()
    {
        Assert.Equal(new PlayerSlain(Timestamp), parser.Parse(Prefix + ": TestShadow has been slain."));
    }

    [Theory]
    [InlineData("#TradeSpammer: TestShadow has been slain.")]
    [InlineData(": TestShadow has received 2 Passive Skill Points.")]
    [InlineData("[SCENE] Set Source [Channel]")]
    [InlineData("[SCENE] Generating level 80 area \"MapChannel\" with seed 1")]
    [InlineData("Tile hash: 2977084374")]
    public void KeepsOnlyTheTimeOfOtherLines(string text)
    {
        var logEvent = parser.Parse(Prefix + text);

        Assert.IsType<ClientLogEvent>(logEvent);
        Assert.Equal(Timestamp, logEvent.Timestamp);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Starting log")]
    [InlineData("2026/12/20 01:16:08 Generating level 80 area \"MapChannel\" with seed 4292206200")]
    public void SkipsLinesThatAreNotLogEntries(string line)
    {
        Assert.Null(parser.Parse(line));
    }
}
