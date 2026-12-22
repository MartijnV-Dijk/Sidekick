using System.Text.Json;
using Sidekick.Game.ItemDefinitions;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

/// <summary>
/// Every Path of Exile 2 item in the repository's data.
/// </summary>
internal static class RealItems
{
    public static List<ItemDefinition> Read()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "Sidekick.slnx"))) folder = folder.Parent!;

        using var stream = File.OpenRead(Path.Combine(folder.FullName, "data", "poe2", "en", "items.json"));
        return JsonSerializer.Deserialize<List<ItemDefinition>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
}
