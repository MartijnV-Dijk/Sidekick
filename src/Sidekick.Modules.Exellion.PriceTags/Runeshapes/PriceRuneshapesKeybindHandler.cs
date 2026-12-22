using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Common.Settings.Input;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// Takes one picture of the game per press and prices the rewards in it. Sends nothing to the game.
/// </summary>
public sealed class PriceRuneshapesKeybindHandler(
    ISettingsService settingsService,
    IProcessProvider processProvider,
    RuneshapePriceTagger tagger) : KeybindHandler(settingsService, PriceTagSettingKeys.KeyPriceRuneshapes)
{
    private readonly ISettingsService settingsService = settingsService;

    protected override async Task<List<string?>> GetKeybinds() =>
    [
        await settingsService.GetStringAsync(PriceTagSettingKeys.KeyPriceRuneshapes)
    ];

    public override bool IsValid(string _) => processProvider.IsPathOfExileInFocus;

    public override Task Execute(string keybind) => tagger.PinAsync();
}
