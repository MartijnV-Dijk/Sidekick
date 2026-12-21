using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class MapNamesTests
{
    [Theory]
    [InlineData("MapSwampTower", "Swamp Tower")]
    [InlineData("MapUniqueVault", "Unique Vault")]
    [InlineData("MapSpring_", "Spring")]
    [InlineData("MapAugury", "Augury")]
    [InlineData("Abyss_Depths2", "Abyss Depths2")]
    [InlineData("MapRustbowl_NoBoss", "Rustbowl No Boss")]
    public void TurnsAreaIdsIntoMapNames(string areaId, string expected) => Assert.Equal(expected, MapNames.Display(areaId));
}
