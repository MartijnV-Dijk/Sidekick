using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Loot;

public class LootReaderTests
{
    private static readonly LootCurrency Exalted = new("ex", 100);

    [Fact]
    public void KeepsTheNameAndTheWholeStack() =>
        Assert.Equal(
            new LootItem("Exalted Orb", 12, 0.01, Exalted, 5),
            LootReader.FromItem(LootTestItems.ExaltedStack(), new LootPrice(0.01, Exalted), 5));

    [Fact]
    public void CountsSingleItemsAsAStackOfOne() =>
        Assert.Equal(1, LootReader.FromItem(LootTestItems.Ring(), new LootPrice(null, Exalted), 0).StackSize);

    [Fact]
    public void NamesRareItemsByTheirBaseType() =>
        Assert.Equal("Sapphire Ring", LootReader.FromItem(LootTestItems.Ring(), new LootPrice(null, Exalted), 0).Name);

    [Fact]
    public void ReadsStacksWithAThousandsSeparator()
    {
        var item = LootTestItems.ExaltedStack(LootTestItems.ExaltedStackText.Replace("Stack Size: 12/20", "Stack Size: 2,448/5,000"));

        Assert.Equal(2448, LootReader.FromItem(item, new LootPrice(null, null), 0).StackSize);
    }
}
