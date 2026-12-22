using System.Text.Json;
using Sidekick.Game.Ninja;

namespace Sidekick.Modules.Exellion.NinjaPrices;

/// <summary>
/// The poe.ninja entries Exellion priced that Sidekick's data files leave out, such as the whole Forgemarks overview.
/// Copied from the live overviews into ninja-items.json; an entry Sidekick's data gains later is skipped.
/// </summary>
internal sealed record ExtraNinjaItems(List<NinjaExchangeItem> Exchange, List<NinjaStashItem> Stash)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static ExtraNinjaItems Load()
    {
        using var stream = typeof(ExtraNinjaItems).Assembly.GetManifestResourceStream("ninja-items.json")!;
        return JsonSerializer.Deserialize<ExtraNinjaItems>(stream, JsonOptions)!;
    }
}
