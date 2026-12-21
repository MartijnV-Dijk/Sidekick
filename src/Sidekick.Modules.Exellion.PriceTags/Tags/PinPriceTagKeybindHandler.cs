using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Common.Settings.Input;
using Sidekick.Game.Parser;
using Sidekick.Modules.Exellion.MapRuns.Items;

namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <summary>
/// Pins the hovered item's price where the cursor is. Sends exactly one Ctrl+C to the game and nothing else.
/// </summary>
public sealed class PinPriceTagKeybindHandler(
    ISettingsService settingsService,
    IProcessProvider processProvider,
    IInputProvider inputProvider,
    IClipboardProvider clipboardProvider,
    ItemParser itemParser,
    PriceTagPinner pinner) : KeybindHandler(settingsService, PriceTagSettingKeys.KeyPinPriceTag)
{
    private readonly ISettingsService settingsService = settingsService;

    protected override async Task<List<string?>> GetKeybinds() =>
    [
        await settingsService.GetStringAsync(PriceTagSettingKeys.KeyPinPriceTag)
    ];

    public override bool IsValid(string _) => processProvider.IsPathOfExileInFocus;

    public override async Task Execute(string keybind)
    {
        int x = inputProvider.MousePositionX;
        int y = inputProvider.MousePositionY;
        var item = itemParser.TryParseCopied(await clipboardProvider.Copy());
        await pinner.PinAsync(item, x, y);
    }
}
