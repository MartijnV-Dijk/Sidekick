namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public static class PobDirectory
{
    /// <summary>
    /// A dev build runs from deep inside src/, an installed app keeps pob next to its executable, so the nearest pob folder
    /// up the tree is the one to use.
    /// </summary>
    public static string? Find(string startDirectory)
    {
        for (var directory = new DirectoryInfo(startDirectory); directory != null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "pob");
            if (File.Exists(Path.Combine(candidate, "worker.lua")))
            {
                return candidate;
            }
        }

        return null;
    }
}
