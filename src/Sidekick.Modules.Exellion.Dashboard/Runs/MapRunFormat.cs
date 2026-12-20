using System.Globalization;
using System.Text.RegularExpressions;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.Dashboard.Runs;

/// <summary>
/// Turns stored run values into the text Exellion's dashboard shows.
/// </summary>
public static partial class MapRunFormat
{
    public static string Duration(double milliseconds)
    {
        var totalSeconds = (long)Math.Round(milliseconds / 1000, MidpointRounding.AwayFromZero);
        var hours = totalSeconds / 3600;
        var minutes = totalSeconds % 3600 / 60;
        var seconds = totalSeconds % 60;
        return hours > 0 ? $"{hours}:{minutes:00}:{seconds:00}" : $"{minutes}:{seconds:00}";
    }

    public static string StartedAt(long unixMilliseconds, TimeZoneInfo timeZone)
    {
        var startedAt = TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeMilliseconds(unixMilliseconds), timeZone);
        return startedAt.ToString("d MMM HH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Area ids like <c>MapRustbowl_NoBoss</c> or <c>MapSpring_</c> become "Rustbowl No Boss" and "Spring".
    /// </summary>
    public static string MapName(string areaId)
    {
        var name = MapPrefix().Replace(areaId, "");
        name = TrailingUnderscores().Replace(name, "");
        name = name.Replace('_', ' ');
        return WordBoundary().Replace(name, "$1 $2");
    }

    public static string ModifierText(WaystoneModifier modifier)
    {
        var rollIndex = modifier.Matcher.IndexOf('#');
        if (modifier.Roll is not { } roll || rollIndex < 0) return modifier.Matcher;

        return string.Concat(modifier.Matcher.AsSpan(0, rollIndex), Number(roll), modifier.Matcher.AsSpan(rollIndex + 1));
    }

    public static string Bonus(double value) => $"+{Number(value)}%";

    /// <summary>
    /// The text colour the game gives an item of this rarity.
    /// </summary>
    public static string RarityColour(string rarity) => rarity switch
    {
        "Unique" => "text-orange-400",
        "Rare" => "text-yellow-300",
        "Magic" => "text-blue-300",
        _ => "text-stone-300",
    };

    /// <summary>
    /// The bonuses a waystone has, in a few words for the history table, like "+52% rarity, +9% pack size".
    /// </summary>
    public static string BonusSummary(Waystone waystone)
    {
        (double? Value, string Label)[] bonuses =
        [
            (waystone.ItemRarity, "rarity"),
            (waystone.PackSize, "pack size"),
            (waystone.MonsterRarity, "monster rarity"),
            (waystone.DropChance, "waystones"),
        ];
        return string.Join(", ", bonuses
            .Where(bonus => bonus.Value is { } value && value != 0)
            .Select(bonus => $"{Bonus(bonus.Value!.Value)} {bonus.Label}"));
    }

    public static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

    [GeneratedRegex("^Map")]
    private static partial Regex MapPrefix();

    [GeneratedRegex("_+$")]
    private static partial Regex TrailingUnderscores();

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex WordBoundary();
}
