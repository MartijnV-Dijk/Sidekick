using System.Text.Json.Nodes;
using System.Threading.Channels;
using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.PathOfBuilding;

public class PobWorkerTests
{
    private const string BuildJson = """{"name":"Assassin","className":"Monk","ascendancy":"Invoker","level":94,"mainSkill":"Dagger Stab","stats":{"life":1200}}""";

    private const string ComparisonJson = """
        {"item":{"name":"Gloom Loop","base":"Sapphire Ring","rarity":"RARE","type":"Ring"},
         "slots":[{"slot":"Ring 1","label":"Ring 1","replacing":null,
                   "player":[{"stat":"Life","label":"Total Life","before":1200,"after":1241,"diff":41,"better":true}]}]}
        """;

    [Fact]
    public async Task LoadBuildReturnsTheBuildSummary()
    {
        var factory = new FakeProcessFactory(AnswerEverything);
        using var worker = new PobWorker(factory);

        var build = await worker.LoadBuildAsync("C:/builds/assassin.xml");

        Assert.Equal("Assassin", build.Name);
        Assert.Equal(94, build.Level);
        Assert.Equal(1200, build.Stats.Life);
        Assert.Equal("C:/builds/assassin.xml", factory.Processes[0].Requests[0]["buildPath"]!.GetValue<string>());
    }

    [Fact]
    public async Task CompareReturnsTheSlotsWithAnEmptySlotAsNull()
    {
        var factory = new FakeProcessFactory(AnswerEverything);
        using var worker = new PobWorker(factory);
        await worker.LoadBuildAsync("C:/builds/assassin.xml");

        var comparison = await worker.CompareItemAsync("Item Class: Rings");

        var slot = Assert.Single(comparison.Slots);
        Assert.Equal("Gloom Loop", comparison.Item.Name);
        Assert.Null(slot.Replacing);
        Assert.Null(slot.Minion);
        Assert.Equal(41, Assert.Single(slot.Player).Diff);
        Assert.Equal("Item Class: Rings", factory.Processes[0].Requests[1]["itemText"]!.GetValue<string>());
    }

    [Fact]
    public async Task AWorkerErrorBecomesAnException()
    {
        var factory = new FakeProcessFactory(request => [$$"""{"id":{{request["id"]}},"ok":false,"error":"Cannot read build file"}"""]);
        using var worker = new PobWorker(factory);

        var exception = await Assert.ThrowsAsync<PobWorkerException>(() => worker.LoadBuildAsync("C:/missing.xml"));

        Assert.Equal("Cannot read build file", exception.Message);
    }

    [Fact]
    public async Task AFailedStartupReportsPathOfBuildingsMessage()
    {
        var factory = new FakeProcessFactory(AnswerEverything, startupLine: """{"ready":false,"error":"Missing lua-utf8"}""");
        using var worker = new PobWorker(factory);

        var exception = await Assert.ThrowsAsync<PobWorkerException>(() => worker.LoadBuildAsync("C:/builds/assassin.xml"));

        Assert.Contains("Missing lua-utf8", exception.Message);
        Assert.True(factory.Processes[0].IsDisposed);
    }

    [Fact]
    public async Task SkipsAnswersToOtherRequests()
    {
        var factory = new FakeProcessFactory(request => ["""{"id":999,"ok":true}""", .. AnswerEverything(request)]);
        using var worker = new PobWorker(factory);

        var build = await worker.LoadBuildAsync("C:/builds/assassin.xml");

        Assert.Equal("Assassin", build.Name);
    }

    [Fact]
    public async Task RestartsWithTheLastBuildAndEquippedItemsAfterTheWorkerDies()
    {
        var factory = new FakeProcessFactory(AnswerEverything);
        using var worker = new PobWorker(factory);
        await worker.LoadBuildAsync("C:/builds/assassin.xml");
        await worker.EquipItemAsync("Item Class: Rings", "Ring 1");
        factory.Processes[0].Die();

        await Assert.ThrowsAsync<PobWorkerException>(() => worker.CompareItemAsync("Item Class: Rings"));
        await worker.CompareItemAsync("Item Class: Rings");

        Assert.Equal(["load", "equip", "compare"], factory.Processes[1].Commands);
    }

    [Fact]
    public async Task StartsWithoutABuildAfterStop()
    {
        var factory = new FakeProcessFactory(AnswerEverything);
        using var worker = new PobWorker(factory);
        await worker.LoadBuildAsync("C:/builds/assassin.xml");

        await worker.StopAsync();
        await worker.CompareItemAsync("Item Class: Rings");

        Assert.True(factory.Processes[0].IsDisposed);
        Assert.Equal(["compare"], factory.Processes[1].Commands);
    }

    private static string[] AnswerEverything(JsonObject request)
    {
        var id = request["id"]!.GetValue<int>();
        var body = request["cmd"]!.GetValue<string>() == "compare" ? ComparisonJson : $$"""{"build":{{BuildJson}}}""";
        var answer = JsonNode.Parse(body)!.AsObject();
        answer["id"] = id;
        answer["ok"] = true;
        return [answer.ToJsonString()];
    }

    private sealed class FakeProcessFactory(Func<JsonObject, string[]> answer, string startupLine = """{"ready":true}""") : IPobProcessFactory
    {
        public List<FakeProcess> Processes { get; } = [];

        public IPobProcess Start()
        {
            var process = new FakeProcess(answer, startupLine);
            Processes.Add(process);
            return process;
        }
    }

    private sealed class FakeProcess : IPobProcess
    {
        private readonly Func<JsonObject, string[]> answer;
        private readonly Channel<string?> output = Channel.CreateUnbounded<string?>();
        private bool isDead;

        public FakeProcess(Func<JsonObject, string[]> answer, string startupLine)
        {
            this.answer = answer;
            output.Writer.TryWrite(startupLine);
        }

        public List<JsonObject> Requests { get; } = [];

        public IEnumerable<string> Commands => Requests.Select(request => request["cmd"]!.GetValue<string>());

        public bool IsDisposed { get; private set; }

        public void Die() => isDead = true;

        public async Task<string?> ReadLineAsync(CancellationToken cancellationToken) => await output.Reader.ReadAsync(cancellationToken);

        public Task WriteLineAsync(string line)
        {
            if (isDead)
            {
                output.Writer.TryWrite(null);
                return Task.CompletedTask;
            }

            var request = JsonNode.Parse(line)!.AsObject();
            Requests.Add(request);
            foreach (var response in answer(request))
            {
                output.Writer.TryWrite(response);
            }

            return Task.CompletedTask;
        }

        public void Dispose() => IsDisposed = true;
    }
}
