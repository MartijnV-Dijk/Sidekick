using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

/// <summary>
/// Keeps one worker process running, since starting Path of Building takes about two seconds. Requests go one at a time,
/// like the worker reads them. When the worker dies, the next request starts a new one with the last build and the items
/// equipped since.
/// </summary>
public sealed class PobWorker(IPobProcessFactory processFactory) : IPobWorker, IDisposable
{
    /// <summary>
    /// Loading a large build takes under two seconds, so a silent worker this long is stuck.
    /// </summary>
    private static readonly TimeSpan ResponseTimeout = TimeSpan.FromSeconds(30);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly SemaphoreSlim requestGate = new(1, 1);
    private readonly List<PobRequest> equipsSinceLoad = [];
    private IPobProcess? process;
    private string? buildPath;
    private int nextRequestId = 1;

    public Task<PobBuildSummary> LoadBuildAsync(string buildPath) => RunExclusiveAsync(async () =>
    {
        this.buildPath = buildPath;
        equipsSinceLoad.Clear();
        if (process == null) await StartAsync();
        var response = await SendAsync<PobBuildResponse>(PobRequest.Load(buildPath));
        return response.Build;
    });

    public Task<PobItemComparison> CompareItemAsync(string itemText) => RunExclusiveAsync(async () =>
    {
        await EnsureRunningWithLastBuildAsync();
        return await SendAsync<PobItemComparison>(PobRequest.Compare(itemText));
    });

    public Task<PobBuildSummary> EquipItemAsync(string itemText, string slot) => RunExclusiveAsync(async () =>
    {
        await EnsureRunningWithLastBuildAsync();
        var equip = PobRequest.Equip(itemText, slot);
        var response = await SendAsync<PobBuildResponse>(equip);
        equipsSinceLoad.Add(equip);
        return response.Build;
    });

    public Task StopAsync() => RunExclusiveAsync(() =>
    {
        buildPath = null;
        equipsSinceLoad.Clear();
        StopProcess();
        return Task.FromResult(true);
    });

    private async Task<TResult> RunExclusiveAsync<TResult>(Func<Task<TResult>> request)
    {
        await requestGate.WaitAsync();
        try
        {
            return await request();
        }
        finally
        {
            requestGate.Release();
        }
    }

    private async Task EnsureRunningWithLastBuildAsync()
    {
        if (process != null) return;

        await StartAsync();
        if (buildPath == null) return;

        await SendAsync<PobBuildResponse>(PobRequest.Load(buildPath));
        foreach (var equip in equipsSinceLoad)
        {
            await SendAsync<PobBuildResponse>(equip);
        }
    }

    private async Task StartAsync()
    {
        var started = processFactory.Start();
        process = started;

        using var startup = JsonDocument.Parse(await ReadLineAsync(started));
        if (startup.RootElement.GetProperty("ready").GetBoolean()) return;

        StopProcess();
        var error = startup.RootElement.TryGetProperty("error", out var message) ? message.GetString() : null;
        throw new PobWorkerException($"Path of Building failed to start: {error}");
    }

    private async Task<TResponse> SendAsync<TResponse>(PobRequest request)
    {
        var running = process ?? throw new PobWorkerException("Path of Building is not running");
        var numbered = request with { Id = nextRequestId++ };
        await running.WriteLineAsync(JsonSerializer.Serialize(numbered, JsonOptions));

        while (true)
        {
            using var response = JsonDocument.Parse(await ReadLineAsync(running));
            var root = response.RootElement;
            var isAnswer = root.TryGetProperty("id", out var id) && id.GetInt32() == numbered.Id;
            if (!isAnswer) continue;

            if (!root.GetProperty("ok").GetBoolean())
            {
                throw new PobWorkerException(root.GetProperty("error").GetString() ?? "Path of Building could not answer");
            }

            return root.Deserialize<TResponse>(JsonOptions) ?? throw new PobWorkerException("Path of Building sent an empty answer");
        }
    }

    private async Task<string> ReadLineAsync(IPobProcess running)
    {
        using var timeout = new CancellationTokenSource(ResponseTimeout);
        string? line;
        try
        {
            line = await running.ReadLineAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            StopProcess();
            throw new PobWorkerException("Path of Building did not answer in time");
        }

        if (line != null) return line;

        StopProcess();
        throw new PobWorkerException("Path of Building stopped");
    }

    private void StopProcess()
    {
        process?.Dispose();
        process = null;
    }

    public void Dispose()
    {
        StopProcess();
        requestGate.Dispose();
    }
}
