using Sidekick.Modules.Exellion.Dashboard.Runs;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.Dashboard.Tests.Runs;

public class MapRunFormatTests
{
    [Theory]
    [InlineData(45_000, "0:45")]
    [InlineData(5 * 60_000 + 3_000, "5:03")]
    [InlineData(2 * 3_600_000 + 4 * 60_000, "2:04:00")]
    [InlineData(59_500, "1:00")]
    public void FormatsDurations(double milliseconds, string expected) => Assert.Equal(expected, MapRunFormat.Duration(milliseconds));

    [Fact]
    public void ShowsWhenARunStartedInTheLocalTimeZone() =>
        Assert.Equal("20 Dec 18:32", MapRunFormat.StartedAt(1734715920000, ZoneTimeProvider.Amsterdam));

    [Theory]
    [InlineData("MapSwampTower", "Swamp Tower")]
    [InlineData("MapUniqueVault", "Unique Vault")]
    [InlineData("MapSpring_", "Spring")]
    [InlineData("MapAugury", "Augury")]
    [InlineData("Abyss_Depths2", "Abyss Depths2")]
    [InlineData("MapRustbowl_NoBoss", "Rustbowl No Boss")]
    public void TurnsAreaIdsIntoMapNames(string areaId, string expected) => Assert.Equal(expected, MapRunFormat.MapName(areaId));

    [Fact]
    public void PutsTheRollIntoTheModifierText() =>
        Assert.Equal("20% more Monster Life", MapRunFormat.ModifierText(new WaystoneModifier("#% more Monster Life", 20)));

    [Fact]
    public void KeepsModifiersWithoutARollAsTheyAre() =>
        Assert.Equal("Monsters are Armoured", MapRunFormat.ModifierText(new WaystoneModifier("Monsters are Armoured", null)));

    [Fact]
    public void ListsOnlyTheBonusesTheWaystoneHas() =>
        Assert.Equal("+52% rarity, +9% pack size", MapRunFormat.BonusSummary(Fixtures.RareTier14));

    [Theory]
    [InlineData("Unique", "text-orange-400")]
    [InlineData("Rare", "text-yellow-300")]
    [InlineData("Magic", "text-blue-300")]
    [InlineData("Normal", "text-stone-300")]
    public void ColoursEachRarityLikeTheGame(string rarity, string expected) => Assert.Equal(expected, MapRunFormat.RarityColour(rarity));
}
