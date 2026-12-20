using System.Globalization;
using System.Text.RegularExpressions;

namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

/// <summary>
/// Reads the Client.txt lines the map run recorder needs, following Exellion's client log parser rule for rule so
/// both apps turn the same log into the same runs.
/// </summary>
/// <param name="timeZone">The zone the log's times are in: the game writes local time without saying which.</param>
public sealed partial class ClientLogParser(TimeZoneInfo timeZone)
{
    private const string AfkOn = "AFK mode is now ON. Autoreply \"This player is AFK.\"";
    private const string AfkOff = "AFK mode is now OFF.";

    public ClientLogEvent? Parse(string line)
    {
        var lineMatch = LogLine().Match(line);
        if (!lineMatch.Success) return null;

        var timestamp = ToUnixMilliseconds(lineMatch.Groups["datetime"].Value);
        var text = lineMatch.Groups["text"].Value;

        if (text.StartsWith('['))
        {
            var namespaceEnd = text.IndexOf(']');
            if (namespaceEnd != -1)
            {
                var isGameStart = text[1..namespaceEnd] == "STARTUP" && text[(namespaceEnd + 1)..].Trim() == "Game Start";
                return isGameStart ? new GameStarted(timestamp) : new ClientLogEvent(timestamp);
            }
        }

        if (text.StartsWith(':')) return ParseInfoMessage(text, timestamp);

        var zoneMatch = ZoneGenerated().Match(text);
        if (zoneMatch.Success)
        {
            return new ZoneLoaded(
                timestamp,
                zoneMatch.Groups["zone"].Value,
                int.Parse(zoneMatch.Groups["area_level"].Value, CultureInfo.InvariantCulture),
                long.Parse(zoneMatch.Groups["seed"].Value, CultureInfo.InvariantCulture));
        }

        return new ClientLogEvent(timestamp);
    }

    private static ClientLogEvent ParseInfoMessage(string text, long timestamp)
    {
        var message = text[1..].Trim();
        if (message is AfkOn or AfkOff) return new AfkChanged(timestamp, message == AfkOn);

        var levelUp = LevelUp().Match(message);
        if (levelUp.Success) return new LevelReached(timestamp, levelUp.Groups["char_name"].Value);

        if (PermanentBonus().IsMatch(message) || SkillPoints().IsMatch(message)) return new ClientLogEvent(timestamp);

        return Slain().IsMatch(text) ? new PlayerSlain(timestamp) : new ClientLogEvent(timestamp);
    }

    private long ToUnixMilliseconds(string localTime)
    {
        var parsed = DateTime.ParseExact(localTime, "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
        return new DateTimeOffset(parsed, timeZone.GetUtcOffset(parsed)).ToUnixTimeMilliseconds();
    }

    [GeneratedRegex(@"^(?<datetime>[0-9]{4}/[0-9]{2}/[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}) [0-9]+ [a-f0-9]+ \[\S+ \S+ \S+\] (?<text>.*)$")]
    private static partial Regex LogLine();

    [GeneratedRegex(@"^Generating level (?<area_level>[0-9]+) area ""(?<zone>.*)"" with seed (?<seed>[0-9]+)$")]
    private static partial Regex ZoneGenerated();

    [GeneratedRegex(@"^(?<char_name>.*) \((?<char_class>.*)\) is now level (?<level>[0-9]+)$")]
    private static partial Regex LevelUp();

    [GeneratedRegex(".+ has received .+")]
    private static partial Regex PermanentBonus();

    [GeneratedRegex(@"You have received ([0-9]+|an?) .* Skill Points?\.")]
    private static partial Regex SkillPoints();

    [GeneratedRegex(".+ has been slain.")]
    private static partial Regex Slain();
}
