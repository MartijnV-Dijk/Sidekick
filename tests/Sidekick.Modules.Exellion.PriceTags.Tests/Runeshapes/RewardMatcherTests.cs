using System.Text.Json;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

/// <summary>
/// Matches against every Path of Exile 2 item name Sidekick knows, since the close names are what can go wrong.
/// </summary>
public class RewardMatcherTests
{
    private static readonly RewardMatcher Matcher = new(ReadDefinitions());

    private static List<ItemDefinition> ReadDefinitions()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "Sidekick.slnx"))) folder = folder.Parent!;

        using var stream = File.OpenRead(Path.Combine(folder.FullName, "data", "poe2", "en", "items.json"));
        return JsonSerializer.Deserialize<List<ItemDefinition>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    [Theory]
    [InlineData("Exalted Orb")]
    [InlineData("Storm Rune")]
    [InlineData("Bear Idol")]
    [InlineData("Farrul's Rune of the Chase")]
    [InlineData("Uncut Skill Gem (Level 19)")]
    public void FindsANameReadExactly(string name) => Assert.Equal(name, Matcher.Match(name)?.Name);

    [Theory]
    [InlineData("Exa1ted 0rb", null)]
    [InlineData("Exalled Orb", "Exalted Orb")]
    [InlineData("exaltedorb", "Exalted Orb")]
    [InlineData("Farruls Rune ofthe Chasc", "Farrul's Rune of the Chase")]
    [InlineData("Uncut Skill Gern (Level 19)", "Uncut Skill Gem (Level 19)")]
    public void AllowsForMisreadLetters(string read, string? name) => Assert.Equal(name, Matcher.Match(read)?.Name);

    [Theory]
    [InlineData("Stome Rune")]
    [InlineData("Baar Idol")]
    public void FindsNothingWhenTwoNamesAreAsClose(string read) => Assert.Null(Matcher.Match(read));

    [Theory]
    [InlineData("Uncut Skill Gem (Level 1g)")]
    [InlineData("Uncut Skill Gem (Level lg)")]
    [InlineData("Uncut Skill Gem (Level 1 9)")]
    public void FindsNothingWhenALevelIsMisread(string read) => Assert.Null(Matcher.Match(read));

    [Theory]
    [InlineData("Random Currency")]
    [InlineData("Runeshape Combinations")]
    [InlineData("12")]
    [InlineData("")]
    public void FindsNothingForOtherText(string read) => Assert.Null(Matcher.Match(read));
}
