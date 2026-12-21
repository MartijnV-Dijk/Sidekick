using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// The tablets of each run, in a file of their own next to the run history. Exellion rebuilds a run from the fields it
/// knows, so tablets in the run's own line would be wiped whenever Exellion rewrote that run. Only Sidekick writes this
/// file, so it is read once; a run's latest line wins. <see cref="MapRunStore"/> calls it under its lock.
/// </summary>
internal sealed class RunTabletsFile(string filePath, ILogger logger)
{
    public const string FileName = "map-run-tablets.ndjson";

    private Dictionary<string, (IReadOnlyList<Tablet> Tablets, string Line)>? savedByRunId;

    public string FilePath => filePath;

    public IReadOnlyList<Tablet>? Find(string runId) => SavedByRunId().TryGetValue(runId, out var saved) ? saved.Tablets : null;

    /// <returns>The line to append, or null when the run already has these tablets.</returns>
    public string? Remember(string runId, IReadOnlyList<Tablet> tablets)
    {
        var line = JsonSerializer.Serialize(new RunTablets(runId, tablets), MapRunStore.JsonOptions);
        var savedByRunId = SavedByRunId();
        if (savedByRunId.TryGetValue(runId, out var saved) && saved.Line == line) return null;

        savedByRunId[runId] = (tablets, line);
        return line;
    }

    private Dictionary<string, (IReadOnlyList<Tablet> Tablets, string Line)> SavedByRunId()
    {
        if (savedByRunId != null) return savedByRunId;

        savedByRunId = [];
        if (!File.Exists(filePath)) return savedByRunId;

        try
        {
            foreach (var line in File.ReadLines(filePath).Where(line => line.Length > 0))
            {
                if (TryRead(line) is { } runTablets)
                {
                    savedByRunId[runTablets.RunId] = (runTablets.Tablets, line);
                }
                else
                {
                    logger.LogWarning("[MapRuns] Skipped a damaged line in {FilePath}", filePath);
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogError(exception, "[MapRuns] Could not read {FilePath}", filePath);
        }

        return savedByRunId;
    }

    private static RunTablets? TryRead(string line)
    {
        try
        {
            return JsonSerializer.Deserialize<RunTablets>(line, MapRunStore.JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
