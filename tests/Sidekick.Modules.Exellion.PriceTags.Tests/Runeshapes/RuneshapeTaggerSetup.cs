using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Sidekick.Common.Platform;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Providers;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Loot;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Sidekick.Modules.Exellion.PriceTags.Localization;
using Sidekick.Modules.Exellion.PriceTags.Runeshapes;
using Sidekick.Modules.Exellion.PriceTags.Tags;
using Sidekick.Modules.Exellion.Testing;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

internal sealed class RuneshapeTaggerSetup : IDisposable
{
    public RuneshapeTaggerSetup(ITextRecognizer textRecognizer, IEnumerable<ItemDefinition> definitions)
    {
        var resources = new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider().GetRequiredService<IStringLocalizer<PriceTagsResources>>();
        var definitionProvider = new ItemDefinitionProvider(null!, null!, null!, null!, null!, null!);
        definitionProvider.InvariantDefinitions.AddRange(definitions);
        Pricer.Setup(pricer => pricer.PriceAsync(It.IsAny<Item>())).ReturnsAsync(new LootPrice(null, null));
        Tagger = new RuneshapePriceTagger(Screen.Object, textRecognizer, definitionProvider, Pricer.Object, Board, resources, NullLogger<RuneshapePriceTagger>.Instance);
    }

    public Mock<IGameScreen> Screen { get; } = new();

    public Mock<ILootPricer> Pricer { get; } = new();

    public PriceTagBoard Board { get; } = new(new ManualTimeProvider(), Mock.Of<IInputProvider>(), Mock.Of<IClientLogFollower>());

    public RuneshapePriceTagger Tagger { get; }

    public void Shows(ScreenImage? picture) =>
        Screen.Setup(screen => screen.CaptureTopLeft(It.IsAny<double>(), It.IsAny<double>())).Returns(picture);

    public void Prices(string name, double divines) =>
        Pricer.Setup(pricer => pricer.PriceAsync(It.Is<Item>(item => item.InvariantDefinition!.Name == name))).ReturnsAsync(new LootPrice(divines, new LootCurrency("c", 100), new LootCurrency("ex", 1000)));

    public void Dispose() => Board.Dispose();
}
