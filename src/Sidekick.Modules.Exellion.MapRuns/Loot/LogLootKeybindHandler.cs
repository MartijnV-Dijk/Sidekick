using Sidekick.Common.Exceptions;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Common.Settings.Input;
using Sidekick.Game.Parser;
using Sidekick.Game.Parser.Items;

namespace Sidekick.Modules.Exellion.MapRuns.Loot;

/// <summary>
/// Logs the hovered item as loot. Sends exactly one Ctrl+C to the game and nothing else, also when the copy fails,
/// where Sidekick's price check passes its key on to the game.
/// </summary>
public sealed class LogLootKeybindHandler(
    ISettingsService settingsService,
    IProcessProvider processProvider,
    IClipboardProvider clipboardProvider,
    ItemParser itemParser,
    LootLogger lootLogger,
    LootToast lootToast) : KeybindHandler(settingsService, MapRunSettingKeys.KeyLogLoot)
{
    private readonly ISettingsService settingsService = settingsService;

    protected override async Task<List<string?>> GetKeybinds() =>
    [
        await settingsService.GetStringAsync(MapRunSettingKeys.KeyLogLoot)
    ];

    public override bool IsValid(string _) => processProvider.IsPathOfExileInFocus;

    public override async Task Execute(string keybind)
    {
        var text = await clipboardProvider.Copy();
        lootToast.Show(await lootLogger.LogAsync(TryParse(text)));
    }

    private Item? TryParse(string? text)
    {
        if (string.IsNullOrEmpty(text)) return null;

        try
        {
            return itemParser.ParseItem(text);
        }
        catch (UnparsableException)
        {
            return null;
        }
    }
}
