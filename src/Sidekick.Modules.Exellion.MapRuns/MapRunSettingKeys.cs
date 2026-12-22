namespace Sidekick.Modules.Exellion.MapRuns;

public static class MapRunSettingKeys
{
    /// <summary>
    /// The last Client.txt path the running game gave.
    /// </summary>
    public const string ClientLogPath = "Exellion_ClientLogPath";

    /// <summary>
    /// The hotkey that logs the hovered item as loot.
    /// </summary>
    public const string KeyLogLoot = "Exellion_KeyLogLoot";

    /// <summary>
    /// The player's mark for each waystone and tablet modifier they marked, by its text with <c>#</c> for the roll,
    /// the same text Exellion's map check keys its marks by.
    /// </summary>
    public const string ModifierMarks = "Exellion_ModifierMarks";
}
