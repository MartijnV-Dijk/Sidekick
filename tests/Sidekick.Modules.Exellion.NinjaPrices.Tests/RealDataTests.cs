using System.Text.Json;
using Moq;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Ninja;
using Sidekick.Game.Providers;
using Xunit;

namespace Sidekick.Modules.Exellion.NinjaPrices.Tests;

/// <summary>
/// Runs the filler over the repository's Path of Exile 2 data, linked the way Sidekick's providers link it.
/// </summary>
public class RealDataTests : IAsyncLifetime
{
    /// <summary>
    /// Entries Sidekick's data has no item definition for yet, so no item reads as them. Upstream's data update of
    /// 19 December 2026 adds them; remove each one here once an upstream sync brings it in.
    /// </summary>
    private static readonly HashSet<string> EntriesWithoutADefinition =
    [
        "sanguar-oil",
        "sanguar-resin",
        "sanguar-thread",
        "thunderstep-runemastered-studded-boots",
    ];

    private readonly NinjaProvider ninjaProvider = new(null!, null!, null!);
    private readonly ItemDefinitionProvider definitionProvider = new(null!, null!, null!, null!, null!, null!);

    public async Task InitializeAsync()
    {
        var dataFolder = Path.Combine(RepositoryRoot(), "data", "poe2");
        foreach (var entry in Read<NinjaExchangeItem>(dataFolder, "ninja-exchange-items.json"))
        {
            ninjaProvider.ExchangeItems.TryAdd(entry.DetailsId, []);
            ninjaProvider.ExchangeItems[entry.DetailsId].Add(entry);
        }

        foreach (var entry in Read<NinjaStashItem>(dataFolder, "ninja-stash-items.json"))
        {
            ninjaProvider.StashItems.TryAdd(entry.DetailsId, []);
            ninjaProvider.StashItems[entry.DetailsId].Add(entry);
        }

        foreach (var definition in Read<ItemDefinition>(dataFolder, Path.Combine("en", "items.json")))
        {
            definition.NinjaExchangeItems = definition.NinjaExchangeItemIds?.SelectMany(id => ninjaProvider.ExchangeItems.GetValueOrDefault(id) ?? []).ToList();
            definition.NinjaStashItems = definition.NinjaStashItemIds?.SelectMany(id => ninjaProvider.StashItems.GetValueOrDefault(id) ?? []).ToList();
            definitionProvider.InvariantDefinitions.Add(definition);
        }

        var settings = new Mock<ISettingsService>();
        settings.Setup(x => x.GetGameAsync()).ReturnsAsync(GameType.Poe2);
        await new NinjaLinkFiller(settings.Object, ninjaProvider, definitionProvider).Initialize();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static List<T> Read<T>(string dataFolder, string fileName)
    {
        using var stream = File.OpenRead(Path.Combine(dataFolder, fileName));
        return JsonSerializer.Deserialize<List<T>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "Sidekick.slnx"))) folder = folder.Parent!;
        return folder.FullName;
    }

    [Theory]
    [InlineData("Currency", "Transmutation Shard", null)]
    [InlineData("Fragments", "Simulacrum Splinter", null)]
    [InlineData("Abyss", "Gnawed Jawbone", null)]
    [InlineData("UncutGems", "Uncut Skill Gem (Level 9)", null)]
    [InlineData("LineageSupportGems", "Solerai's Spite", null)]
    [InlineData("Essences", "Essence of Enhancement", null)]
    [InlineData("SoulCores", "Soul Core of Tacati", null)]
    [InlineData("Idols", "Fox Idol", null)]
    [InlineData("Runes", "Lesser Iron Rune", null)]
    [InlineData("Ritual", "Omen of Light", null)]
    [InlineData("Expedition", "Perfect Flux", null)]
    [InlineData("Delirium", "Liquid Paranoia", null)]
    [InlineData("Breach", "Flesh Catalyst", null)]
    [InlineData("Verisium", "Swift Alloy", null)]
    [InlineData("Forgemarks", "Bloodvial of Eldra", null)]
    [InlineData("UniqueWeapons", "Redbeak", "Shortsword")]
    [InlineData("UniqueArmours", "Fidelio", "Shaded Mask")]
    [InlineData("UniqueAccessories", "Fellflight", "Stellar Amulet")]
    [InlineData("UniqueFlasks", "Cradle of Blood", "Anemic Flask")]
    [InlineData("UniqueCharms", "The Black Cat", "Grounding Charm")]
    [InlineData("UniqueJewels", "Pale Sovereign's Demand", "Diamond")]
    [InlineData("UniqueSanctumRelics", "The Last Flame", "Incense Relic")]
    [InlineData("UniqueTablets", "Clear Skies", "Delirium Tablet")]
    [InlineData("PrecursorTablets", "Overseer Tablet", null)]
    public void PricesAnItemOfEachOverviewExellionPriced(string overview, string name, string? baseType)
    {
        var definition = definitionProvider.InvariantDefinitions.Single(definition =>
            definition.Name == name && (baseType == null || definition.TradeItems!.Any(tradeItem => tradeItem.Type == baseType)));

        var overviews = (definition.NinjaExchangeItems ?? []).Select(item => item.Type)
            .Concat((definition.NinjaStashItems ?? []).Select(item => item.Type));
        Assert.Contains(overview, overviews);
    }

    [Fact]
    public void LinksTheNormalOverseerTabletBesideTheMagicAndRareOnes()
    {
        var overseerTablet = definitionProvider.InvariantDefinitions.Single(definition => definition.Name == "Overseer Tablet");

        Assert.Equal(["Magic", "Normal", "Rare"], overseerTablet.NinjaStashItems!.Select(item => item.Variant).Order());
    }

    [Fact]
    public void LinksEveryEntryThatHasAnItemDefinition()
    {
        var extraItems = ExtraNinjaItems.Load();
        var linkedIds = definitionProvider.InvariantDefinitions
            .SelectMany(definition => (definition.NinjaExchangeItems ?? []).Select(item => item.DetailsId)
                .Concat((definition.NinjaStashItems ?? []).Select(item => item.DetailsId)))
            .ToHashSet();
        var allIds = ninjaProvider.ExchangeItems.Keys
            .Concat(ninjaProvider.StashItems.Keys)
            .Concat(extraItems.Exchange.Select(item => item.DetailsId))
            .Concat(extraItems.Stash.Select(item => item.DetailsId));

        var unlinked = allIds.Where(id => !linkedIds.Contains(id)).ToHashSet();

        Assert.Subset(EntriesWithoutADefinition, unlinked);
    }
}
