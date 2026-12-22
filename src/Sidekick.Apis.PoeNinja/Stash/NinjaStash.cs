using Sidekick.Apis.PoeNinja.Exchange.Models;
using Sidekick.Apis.PoeNinja.Stash.Models;
using Sidekick.Game.Ninja;
namespace Sidekick.Apis.PoeNinja.Stash;

public class NinjaStash
{
    public NinjaStash(ApiStashLine line, ApiStashOverview result)
    {
        DetailsId = line.DetailsId;
        LastUpdated = result.LastUpdated;
        ChaosValue = PrimaryValueIn(line, result.Core, "chaos") ?? line.ChaosValue;
        DivineValue = PrimaryValueIn(line, result.Core, "divine") ?? line.DivineValue;
        ExaltedValue = PrimaryValueIn(line, result.Core, "exalted") ?? line.ExaltedValue;
        ListingCount = line.ListingCount;
        Sparkline = line.SparkLine;
    }

    /// <summary>
    /// Path of Exile 2's stash overview sends one value in its primary currency and the rates to the others, where Path of Exile 1's sends each value.
    /// </summary>
    private static decimal? PrimaryValueIn(ApiStashLine line, ApiExchangeCore? core, string currency)
    {
        if (core == null) return null;
        return currency == core.Primary ? line.PrimaryValue : line.PrimaryValue * core.Rates.GetValueOrDefault(currency);
    }

    public string? DetailsId { get; set; }

    public DateTimeOffset LastUpdated { get; set; }

    public decimal ChaosValue { get; set; }
    public decimal DivineValue { get; set; }
    public decimal ExaltedValue { get; set; }
    public int ListingCount { get; set; }

    public ApiSparkline? Sparkline { get; set; }

    public required Uri? DetailsUrl { get; set; }

    public required NinjaStashItem Item { get; set; }
}
