using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.PathOfBuilding;

public class LuaJitPobProcessTests
{
    [PathOfBuildingFact]
    public async Task TheRealWorkerStartsAndAnswersOverTheProtocol()
    {
        using var worker = new PobWorker(new LuaJitPobProcessFactory(NullLogger<LuaJitPobProcess>.Instance));

        var exception = await Assert.ThrowsAsync<PobWorkerException>(() => worker.LoadBuildAsync("C:/no such folder/build.xml"));

        Assert.StartsWith("Cannot read build file", exception.Message);
    }
}
