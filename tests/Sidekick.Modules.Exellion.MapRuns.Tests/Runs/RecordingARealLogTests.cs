using System.Text.Json;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

/// <summary>
/// The expected file is what Exellion's own parser and recorder made of the same excerpt of a real Client.txt.
/// </summary>
public class RecordingARealLogTests
{
    private static string Sample(string fileName) => Path.Combine(AppContext.BaseDirectory, "ClientLog", "Samples", fileName);

    [Fact]
    public void RecordsTheRunsExellionRecords()
    {
        var parser = new ClientLogParser(TestTimeZones.Amsterdam);
        var recorder = new RunRecorder();
        var latestRuns = new Dictionary<string, MapRun>();

        foreach (var line in File.ReadLines(Sample("two-maps.txt")))
        {
            var logEvent = parser.Parse(line);
            if (logEvent == null) continue;

            foreach (var run in recorder.Handle(logEvent))
            {
                latestRuns[run.Id] = run;
            }
        }

        Assert.Equal(
            File.ReadAllLines(Sample("two-maps.expected.ndjson")),
            latestRuns.Values.Select(run => JsonSerializer.Serialize(run, MapRunStore.JsonOptions)));
    }
}
