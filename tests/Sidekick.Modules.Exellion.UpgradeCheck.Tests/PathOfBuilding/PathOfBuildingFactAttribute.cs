using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.PathOfBuilding;

/// <summary>
/// Runs only where node pob/setup.mjs has built the runtime, since the checkout and LuaJIT are not in git.
/// </summary>
public sealed class PathOfBuildingFactAttribute : FactAttribute
{
    public PathOfBuildingFactAttribute()
    {
        var pobDirectory = PobDirectory.Find(AppContext.BaseDirectory);
        var isSetUp = pobDirectory != null && File.Exists(Path.Combine(pobDirectory, "bin", "luajit.exe"));
        if (!isSetUp) Skip = "Path of Building is not set up, run node pob/setup.mjs";
    }
}
