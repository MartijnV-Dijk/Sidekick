using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Sidekick.Game;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Providers;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.PriceTags.Localization;
using Sidekick.Modules.Exellion.PriceTags.Tags;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// Pins a price beside every reward in the Runeshape Combinations window. The game copies nothing there, so the
/// rewards are read from one picture of the part of the game window where that window opens.
/// </summary>
public sealed class RuneshapePriceTagger(
    IGameScreen gameScreen,
    ITextRecognizer textRecognizer,
    ItemDefinitionProvider itemDefinitionProvider,
    ILootPricer pricer,
    PriceTagBoard board,
    IStringLocalizer<PriceTagsResources> resources,
    ILogger<RuneshapePriceTagger> logger)
{
    /// <summary>
    /// Measured on a 1440 pixels high game: the names end at 716, and the tags start where the captured part ends, so
    /// pressing the hotkey again doesn't read the tags of the previous press.
    /// </summary>
    private const double WidthShare = 730.0 / 1440;

    private const double HeightShare = 1040.0 / 1440;

    /// <summary>
    /// The game's letters are read best at twice the size they have on a 1440 pixels high game.
    /// </summary>
    private const int ReadingHeight = 2080;

    /// <summary>
    /// A reward that stands for any currency item, so no item has its name.
    /// </summary>
    private static readonly ItemDefinition RandomCurrency = new() { Name = "Random Currency" };

    public async Task PinAsync()
    {
        var picture = gameScreen.CaptureTopLeft(WidthShare, HeightShare);
        if (picture == null)
        {
            logger.LogWarning("[RuneshapePrices] The game window could not be captured.");
            return;
        }

        var rewards = RuneshapeWindowReader.Read(await textRecognizer.ReadWordsAsync(picture.ScaledTo(ReadingHeight)));
        if (rewards.Count == 0)
        {
            logger.LogInformation("[RuneshapePrices] The Runeshape Combinations window was not found.");
            return;
        }

        var matcher = new RewardMatcher([.. itemDefinitionProvider.InvariantDefinitions, RandomCurrency]);
        var tags = new List<PriceTag>();
        foreach (var reward in rewards)
        {
            var positionY = picture.Top + reward.CenterY * picture.Height / ReadingHeight;
            tags.Add(await TagAsync(reward, matcher.Match(reward.Name), picture.Left + picture.Width, (int)positionY));
        }

        board.PinAll(tags);
    }

    private async Task<PriceTag> TagAsync(RuneshapeReward reward, ItemDefinition? definition, int positionX, int positionY)
    {
        if (definition == null || reward.Count == null)
        {
            logger.LogInformation("[RuneshapePrices] No confident match for the reward read as {Count} x {Name}.", reward.Count, reward.Name);
            return new PriceTag(positionX, positionY, reward.Name, null, resources.Not_Recognized, PriceTagPlacement.RightOfPoint);
        }

        var item = new Item(GameType.Poe2, new OriginalText(definition.Name)) { Type = definition.Name, Definition = definition, InvariantDefinition = definition };
        var price = await pricer.PriceAsync(item);
        var divines = price.DivineValue * reward.Count;
        var text = divines == null ? resources.No_Price : PriceTagText.Format(divines.Value, price.Currency);
        return new PriceTag(positionX, positionY, definition.Name, divines, text, PriceTagPlacement.RightOfPoint);
    }
}
