using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Sidekick.Common;
using Sidekick.Common.Settings;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;

namespace Sidekick.Modules.Exellion.MapRuns;

public static class StartupExtensions
{
    public static IServiceCollection AddSidekickExellionMapRuns(this IServiceCollection services)
    {
        services.AddSidekickModule(typeof(StartupExtensions).Assembly);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton(provider => new MapRunStore(MapRunStore.ExellionFilePath, provider.GetRequiredService<ILogger<MapRunStore>>()));
        services.AddSidekickInitializableService<IClientLogFollower, ClientLogFollower>();

        services.SetSidekickDefaultSetting(MapRunSettingKeys.KeyLogLoot, "Ctrl+Shift+D");
        services.TryAddSingleton<ILootPricer, LootPricer>();
        services.TryAddSingleton<LootLogger>();
        services.TryAddSingleton<LootToast>();
        services.AddSidekickInputHandler<LogLootKeybindHandler>();

        return services;
    }
}
