using Microsoft.Extensions.DependencyInjection;
using Sidekick.Common;
using Sidekick.Modules.Exellion.Overlay.Loot;
using Sidekick.Modules.Exellion.Overlay.PriceTags;

namespace Sidekick.Modules.Exellion.Overlay;

public static class StartupExtensions
{
    /// <summary>
    /// Adds the windows Exellion shows over the game. Only the desktop app has windows, so only it calls this.
    /// </summary>
    public static IServiceCollection AddSidekickExellionOverlay(this IServiceCollection services)
    {
        services.AddSidekickInitializableService<LootToastPresenter>();
        services.AddSidekickInitializableService<PriceTagPresenter>();
        return services;
    }
}
