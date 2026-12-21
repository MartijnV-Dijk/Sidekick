using Sidekick.Modules.Exellion.PriceTags.Tags;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Tags;

public class PriceTagRankingTests
{
    private static PriceTag Tag(double? divines) => new(100, 100, "Omen of Chance", divines, "");

    private static readonly PriceTag[] Tags = [Tag(7), Tag(2), Tag(0.5), Tag(null)];

    private static PriceTagTier[] Tiers(params PriceTag[] tags) => PriceTagRanking.Rank(tags).Select(ranked => ranked.Tier).ToArray();

    [Fact]
    public void CrownsTheMostValuableItem()
    {
        Assert.Equal(PriceTagTier.Best, Tiers(Tags)[0]);
    }

    [Fact]
    public void HighlightsItemsWorthAtLeastAQuarterOfTheBest()
    {
        var tiers = Tiers(Tags);

        Assert.Equal(PriceTagTier.High, tiers[1]);
        Assert.Equal(PriceTagTier.Normal, tiers[2]);
    }

    [Fact]
    public void MarksItemsWithoutAPrice()
    {
        Assert.Equal(PriceTagTier.Unpriced, Tiers(Tags)[3]);
    }

    [Fact]
    public void CrownsNothingWhenNothingHasAValue()
    {
        Assert.Equal([PriceTagTier.Normal, PriceTagTier.Unpriced], Tiers(Tag(0), Tag(null)));
    }

    [Fact]
    public void CrownsEveryItemSharingTheBestValue()
    {
        Assert.Equal([PriceTagTier.Best, PriceTagTier.Best], Tiers(Tag(3), Tag(3)));
    }

    [Fact]
    public void KeepsTheTagsInTheOrderTheyWerePinned()
    {
        var ranked = PriceTagRanking.Rank(Tags);

        Assert.Equal(Tags, ranked.Select(rankedTag => rankedTag.Tag));
    }
}
