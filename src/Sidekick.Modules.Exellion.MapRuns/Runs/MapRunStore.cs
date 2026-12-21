using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// The run history file Exellion keeps: one JSON run per line, a run's latest line wins. Both apps append to it, so
/// before writing, the store reads what the other app appended since, which keeps a waystone or loot Exellion added.
/// Tablets go to a file of their own next to it, which Exellion never touches.
/// </summary>
public sealed class MapRunStore(string filePath, ILogger<MapRunStore> logger)
{
    private const int MaxLinesPerRunBeforeCompacting = 3;
    private const byte Newline = (byte)'\n';

    /// <summary>
    /// The JSON Exellion writes: camelCase, and characters like apostrophes left unescaped.
    /// </summary>
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly OrderedDictionary<string, string> serializedRunById = new();
    private readonly Lock gate = new();
    private readonly RunTabletsFile tabletsFile = new(Path.Combine(Path.GetDirectoryName(filePath)!, RunTabletsFile.FileName), logger);
    private long bytesRead;

    public static string ExellionFilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "exellion",
        "apt-data",
        "map-runs.ndjson");

    /// <summary>
    /// Raised on the recording thread after runs changed, with each run as it is now stored, so a page shows them
    /// without reading the file again.
    /// </summary>
    public event Action<IReadOnlyList<MapRun>>? RunsRecorded;

    /// <summary>
    /// Every run in its latest version, including what Exellion appended since the last read.
    /// </summary>
    public IReadOnlyList<MapRun> ReadAll()
    {
        lock (gate)
        {
            ReadNewLines();
            return serializedRunById.Values
                .Select(line => JsonSerializer.Deserialize<MapRun>(line, JsonOptions)!)
                .Select(run => run with { Tablets = tabletsFile.Find(run.Id) })
                .ToList();
        }
    }

    public void Record(IEnumerable<MapRun> runs)
    {
        var recorded = new List<MapRun>();
        lock (gate)
        {
            ReadNewLines();

            var newLines = new StringBuilder();
            var newTabletLines = new StringBuilder();
            foreach (var incoming in runs)
            {
                serializedRunById.TryGetValue(incoming.Id, out var storedLine);
                var run = storedLine == null ? incoming : KeepAddedDetails(incoming, JsonSerializer.Deserialize<MapRun>(storedLine, JsonOptions)!);
                var tabletLine = incoming.Tablets == null ? null : tabletsFile.Remember(run.Id, incoming.Tablets);
                run = run with { Tablets = incoming.Tablets ?? tabletsFile.Find(run.Id) };
                var serialized = JsonSerializer.Serialize(run, JsonOptions);
                if (serialized == storedLine && tabletLine == null) continue;

                if (serialized != storedLine)
                {
                    serializedRunById[run.Id] = serialized;
                    newLines.Append(serialized).Append('\n');
                }

                if (tabletLine != null) newTabletLines.Append(tabletLine).Append('\n');
                recorded.Add(run);
            }

            if (newLines.Length > 0) Append(filePath, newLines.ToString());
            if (newTabletLines.Length > 0) Append(tabletsFile.FilePath, newTabletLines.ToString());
        }

        if (recorded.Count > 0) RunsRecorded?.Invoke(recorded);
    }

    /// <summary>
    /// Waystones and loot are added live and never appear in Client.txt, so a run rebuilt from the log must not wipe
    /// them. Tablets are kept the same way, from their own file.
    /// </summary>
    private static MapRun KeepAddedDetails(MapRun incoming, MapRun stored) => incoming with
    {
        Waystone = incoming.Waystone ?? stored.Waystone,
        Loot = MergeLoot(stored.Loot, incoming.Loot),
    };

    /// <summary>
    /// Exellion keeps the live run's loot, which always holds the stored loot when one app runs. The recorder forgets
    /// loot when an import replays the log, and Exellion's loot never reaches this recorder, so the lists are merged
    /// rather than replaced.
    /// </summary>
    private static IReadOnlyList<LootItem>? MergeLoot(IReadOnlyList<LootItem>? stored, IReadOnlyList<LootItem>? incoming)
    {
        if (stored == null || incoming == null) return incoming ?? stored;

        return stored.Union(incoming).OrderBy(loot => loot.AddedAt).ToList();
    }

    private void Append(string path, string lines)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
            stream.Write(Encoding.UTF8.GetBytes(lines));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogError(exception, "[MapRuns] Could not save runs to {FilePath}", path);
        }
    }

    /// <summary>
    /// Reads the lines added since the last read, its own included. A file shorter than what was read means the other
    /// app compacted it, so it is read again from the start.
    /// </summary>
    private void ReadNewLines()
    {
        if (!File.Exists(filePath)) return;

        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        if (stream.Length < bytesRead)
        {
            serializedRunById.Clear();
            bytesRead = 0;
        }

        var isFirstRead = bytesRead == 0;
        stream.Position = bytesRead;
        var unread = new byte[stream.Length - bytesRead];
        stream.ReadExactly(unread);
        stream.Close();

        var completeLength = Array.LastIndexOf(unread, Newline) + 1;
        bytesRead += completeLength;
        var lines = Encoding.UTF8.GetString(unread, 0, completeLength)
            .Split('\n')
            .Select(line => line.TrimEnd('\r'))
            .Where(line => line.Length > 0)
            .ToList();

        foreach (var line in lines)
        {
            var run = TryReadRun(line);
            if (run == null)
            {
                logger.LogWarning("[MapRuns] Skipped a damaged line in {FilePath}", filePath);
                continue;
            }

            serializedRunById[run.Id] = line;
        }

        if (isFirstRead && lines.Count > serializedRunById.Count * MaxLinesPerRunBeforeCompacting) Compact();
    }

    private static MapRun? TryReadRun(string line)
    {
        try
        {
            return JsonSerializer.Deserialize<MapRun>(line, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private void Compact()
    {
        var temporaryPath = filePath + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, string.Concat(serializedRunById.Values.Select(line => line + "\n")));
            File.Move(temporaryPath, filePath, overwrite: true);
            bytesRead = new FileInfo(filePath).Length;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "[MapRuns] Could not compact {FilePath}", filePath);
        }
    }
}
