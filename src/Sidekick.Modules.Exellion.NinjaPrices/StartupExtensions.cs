using Microsoft.Extensions.DependencyInjection;
using Sidekick.Common;

namespace Sidekick.Modules.Exellion.NinjaPrices;

public static class StartupExtensions
{
    public static IServiceCollection AddSidekickExellionNinjaPrices(this IServiceCollection services)
    {
        services.AddSidekickInitializableService<NinjaLinkFiller>();

        return services;
    }
}
