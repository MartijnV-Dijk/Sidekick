using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sidekick.Common;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.PriceTags.Tags;

namespace Sidekick.Modules.Exellion.PriceTags;

public static class StartupExtensions
{
    public static IServiceCollection AddSidekickExellionPriceTags(this IServiceCollection services)
    {
        services.AddSidekickModule(typeof(StartupExtensions).Assembly);

        services.TryAddSingleton(TimeProvider.System);
        services.SetSidekickDefaultSetting(PriceTagSettingKeys.KeyPinPriceTag, "Alt+D");
        services.AddSidekickInitializableService<PriceTagBoard>();
        services.TryAddSingleton<PriceTagPinner>();
        services.AddSidekickInputHandler<PinPriceTagKeybindHandler>();

        return services;
    }
}
