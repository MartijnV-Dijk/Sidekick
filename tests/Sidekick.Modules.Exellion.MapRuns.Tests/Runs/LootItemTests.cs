using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class LootItemTests
{
    private static LootItem Loot(int stackSize = 1, double? divineValue = 0.01) => new("Exalted Orb", stackSize, divineValue, null, 0);

    [Fact]
    public void MultipliesTheUnitPriceByTheStackSize() => Assert.Equal(0.12, Loot(stackSize: 12).TotalDivines(), 6);

    [Fact]
    public void CountsUnpricedItemsAsZero() => Assert.Equal(0, Loot(divineValue: null).TotalDivines());
}
