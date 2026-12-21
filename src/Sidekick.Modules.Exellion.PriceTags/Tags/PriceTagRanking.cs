namespace Sidekick.Modules.Exellion.PriceTags.Tags;

public enum PriceTagTier
{
    Best,
    High,
    Normal,
    Unpriced,
}

public sealed record RankedPriceTag(PriceTag Tag, PriceTagTier Tier);

/// <summary>
/// Picks out the items worth looting among the tagged ones, a port of Exellion's <c>tierByTagId</c>.
/// </summary>
public static class PriceTagRanking
{
    private const double HighShareOfBest = 0.25;

    public static IReadOnlyList<RankedPriceTag> Rank(IReadOnlyList<PriceTag> tags)
    {
        var best = tags.Max(tag => tag.Divines) ?? 0;
        return tags.Select(tag => new RankedPriceTag(tag, TierOf(tag.Divines, best))).ToList();
    }

    private static PriceTagTier TierOf(double? divines, double best) => divines switch
    {
        null => PriceTagTier.Unpriced,
        _ when best <= 0 => PriceTagTier.Normal,
        _ when divines == best => PriceTagTier.Best,
        _ when divines >= best * HighShareOfBest => PriceTagTier.High,
        _ => PriceTagTier.Normal,
    };
}
