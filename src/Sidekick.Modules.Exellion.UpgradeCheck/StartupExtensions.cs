using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sidekick.Common;
using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Sidekick.Modules.Exellion.UpgradeCheck.Overlay;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

namespace Sidekick.Modules.Exellion.UpgradeCheck;

public static class StartupExtensions
{
    public static IServiceCollection AddSidekickExellionUpgradeCheck(this IServiceCollection services)
    {
        services.AddSidekickModule(typeof(StartupExtensions).Assembly);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IPobProcessFactory, LuaJitPobProcessFactory>();
        services.TryAddSingleton<IPobWorker, PobWorker>();
        services.AddSidekickInitializableService<IUpgradeChecker, UpgradeChecker>();
        services.TryAddScoped<UpgradeCheckSession>();

        return services;
    }
}
