using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Settings;
using Sidekick.Modules.Exellion.Testing;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Settings;

public class ClientLogImporterTests
{
    private const string LogPath = @"D:\Games\Path of Exile 2\logs\Client.txt";

    private readonly Mock<IClientLogFollower> follower = new();

    private IRenderedComponent<ClientLogImporter> RenderImporter(ComponentTestContext context)
    {
        context.Services.AddSingleton(follower.Object);
        return context.RenderComponent<ClientLogImporter>();
    }

    private static void Import(IRenderedComponent<ClientLogImporter> importer) =>
        importer.QueryAll("button").Single(button => button.ReadableText() == "Import past runs").Click();

    [Fact]
    public void ShowsTheLogBeingFollowed()
    {
        using var context = new ComponentTestContext();
        follower.Setup(x => x.FollowedPath).Returns(LogPath);

        var importer = RenderImporter(context);

        Assert.Contains($"Recording map runs from {LogPath}", importer.Markup);
    }

    [Fact]
    public void WaitsForTheGameBeforeItKnowsTheLog()
    {
        using var context = new ComponentTestContext();

        var importer = RenderImporter(context);

        Assert.Contains("Waiting for Path of Exile 2", importer.Markup);
    }

    [Fact]
    public void ReportsHowManyRunsTheImportFound()
    {
        using var context = new ComponentTestContext();
        follower.Setup(x => x.ImportAsync()).ReturnsAsync(new ClientLogImport(LogPath, 42));
        var importer = RenderImporter(context);

        Import(importer);

        importer.WaitForAssertion(() => Assert.Contains("Found 42 map runs in Client.txt.", importer.Markup));
    }

    [Fact]
    public void ShowsWhyTheLogCouldNotBeRead()
    {
        using var context = new ComponentTestContext();
        follower.Setup(x => x.ImportAsync()).ThrowsAsync(new IOException("The file is in use."));
        var importer = RenderImporter(context);

        Import(importer);

        importer.WaitForAssertion(() => Assert.Contains("Could not read Client.txt: The file is in use.", importer.Markup));
    }
}
