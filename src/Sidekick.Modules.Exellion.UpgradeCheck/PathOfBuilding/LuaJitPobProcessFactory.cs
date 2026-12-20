using Microsoft.Extensions.Logging;

namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public class LuaJitPobProcessFactory(ILogger<LuaJitPobProcess> logger) : IPobProcessFactory
{
    private const string NotSetUpMessage = "Path of Building is not set up. Run node pob/setup.mjs in the Sidekick folder.";

    public IPobProcess Start()
    {
        var pobDirectory = PobDirectory.Find(AppContext.BaseDirectory) ?? throw new PobWorkerException(NotSetUpMessage);
        var luaJitPath = Path.Combine(pobDirectory, "bin", "luajit.exe");
        var pobSourceDirectory = Path.Combine(pobDirectory, "PathOfBuilding-PoE2", "src");
        if (!File.Exists(luaJitPath) || !Directory.Exists(pobSourceDirectory))
        {
            throw new PobWorkerException(NotSetUpMessage);
        }

        return LuaJitPobProcess.Start(luaJitPath, Path.Combine(pobDirectory, "worker.lua"), pobSourceDirectory, logger);
    }
}
