using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Sidekick.Modules.Exellion.UpgradeCheck.Verdicts;
using Xunit;
using static Sidekick.Modules.Exellion.UpgradeCheck.Tests.StatChanges;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Verdicts;

public class SlotSummarizerTests
{
    [Fact]
    public void MoreDamageAndMoreEhpIsAnUpgrade()
    {
        var slot = Slot("Ring 1", Change("FullDPS", 500, true, 6.1), Change("TotalEHP", 300, true, 3.8));

        Assert.Equal(UpgradeVerdict.Upgrade, SlotSummarizer.Summarize(slot).Verdict);
    }

    [Fact]
    public void LessDamageAndLessEhpIsADowngrade()
    {
        var slot = Slot("Ring 1", Change("FullDPS", -500, false, -6), Change("TotalEHP", -300, false, -4));

        Assert.Equal(UpgradeVerdict.Downgrade, SlotSummarizer.Summarize(slot).Verdict);
    }

    [Fact]
    public void MoreDamageForLessEhpIsATradeOff()
    {
        var slot = Slot("Ring 1", Change("FullDPS", 500, true, 6), Change("TotalEHP", -300, false, -4));

        Assert.Equal(UpgradeVerdict.TradeOff, SlotSummarizer.Summarize(slot).Verdict);
    }

    [Fact]
    public void ChangesUnderHalfAPercentAreNoRealChange()
    {
        var slot = Slot("Ring 1", Change("FullDPS", 2, true, 0.2), Change("TotalEHP", -1, false, -0.3));

        Assert.Equal(UpgradeVerdict.NoChange, SlotSummarizer.Summarize(slot).Verdict);
    }

    [Fact]
    public void UsesTheMostCompleteDamageStatPresent()
    {
        var slot = Slot("Ring 1", Change("TotalDPS", -50, false, -2), Change("CombinedDPS", 80, true, 3));

        var summary = SlotSummarizer.Summarize(slot);

        Assert.Equal(UpgradeVerdict.Upgrade, summary.Verdict);
        Assert.Equal("CombinedDPS", summary.KeyChanges[0].Stat);
    }

    [Fact]
    public void JudgesMinionBuildsByMinionDamage()
    {
        var slot = new PobSlotComparison("Ring 1", "Ring 1", null,
                                         [Change("FullDPS", -100, false, -5)],
                                         [Change("FullDPS", 400, true, 8)]);

        Assert.Equal(UpgradeVerdict.Upgrade, SlotSummarizer.Summarize(slot).Verdict);
    }

    [Fact]
    public void KeyChangesListDamageThenEhpThenPools()
    {
        var slot = Slot("Ring 1",
                        Change("Life", 41, true),
                        Change("FireResist", 5, true),
                        Change("TotalEHP", 300, true, 3.8),
                        Change("FullDPS", 500, true, 6.1));

        var keyStats = SlotSummarizer.Summarize(slot).KeyChanges.Select(change => change.Stat);

        Assert.Equal(["FullDPS", "TotalEHP", "Life"], keyStats);
    }

    [Fact]
    public void FlagsEveryResistanceThatDrops()
    {
        var slot = Slot("Ring 1",
                        Change("FireResist", 5, true),
                        Change("LightningResist", -13, false, before: 75),
                        Change("ChaosResist", -2, false));

        var drops = SlotSummarizer.Summarize(slot).ResistanceDrops.Select(change => change.Stat);

        Assert.Equal(["LightningResist", "ChaosResist"], drops);
    }

    [Fact]
    public void ToleratesAStatListedTwice()
    {
        var slot = Slot("Ring 1", Change("FullDPS", 500, true, 6), Change("FullDPS", 500, true, 6));

        Assert.Equal(UpgradeVerdict.Upgrade, SlotSummarizer.Summarize(slot).Verdict);
    }
}
