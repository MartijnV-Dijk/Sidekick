using Microsoft.Extensions.DependencyInjection;
using Sidekick.Common;

namespace Sidekick.Modules.Exellion.Dashboard;

public static class StartupExtensions
{
    /// <summary>
    /// Adds the dashboard page. It reads runs from the map runs module, so that module has to be added too.
    /// </summary>
    public static IServiceCollection AddSidekickExellionDashboard(this IServiceCollection services)
    {
        services.AddSidekickModule(typeof(StartupExtensions).Assembly);
        return services;
    }
}
