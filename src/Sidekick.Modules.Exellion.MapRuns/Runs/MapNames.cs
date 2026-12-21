using System.Text.RegularExpressions;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

public static partial class MapNames
{
    /// <summary>
    /// Area ids like <c>MapRustbowl_NoBoss</c> or <c>MapSpring_</c> become "Rustbowl No Boss" and "Spring".
    /// </summary>
    public static string Display(string areaId)
    {
        var name = MapPrefix().Replace(areaId, "");
        name = TrailingUnderscores().Replace(name, "");
        name = name.Replace('_', ' ');
        return WordBoundary().Replace(name, "$1 $2");
    }

    [GeneratedRegex("^Map")]
    private static partial Regex MapPrefix();

    [GeneratedRegex("_+$")]
    private static partial Regex TrailingUnderscores();

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex WordBoundary();
}
