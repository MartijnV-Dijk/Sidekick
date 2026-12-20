namespace Sidekick.Modules.Exellion.UpgradeCheck.Builds;

public static class BuildFilePath
{
    /// <summary>
    /// The web host behind the UI answers any program on this PC, so a network path in this setting could make Windows
    /// sign in to a remote share. Only plain drive letter paths to an .xml file are used.
    /// </summary>
    public static bool IsLocalXml(string path) =>
        path.Length > 3
        && char.IsAsciiLetter(path[0])
        && path[1] == ':'
        && path[2] is '\\' or '/'
        && string.Equals(Path.GetExtension(path), ".xml", StringComparison.OrdinalIgnoreCase);
}
