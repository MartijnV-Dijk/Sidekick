using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

public sealed class LuaJitPobProcess : IPobProcess
{
    /// <summary>
    /// The worker exits as soon as its stdin closes, so this only runs out when it hangs.
    /// </summary>
    private static readonly TimeSpan ExitTimeout = TimeSpan.FromSeconds(2);

    private readonly Process process;

    private LuaJitPobProcess(Process process)
    {
        this.process = process;
    }

    public static LuaJitPobProcess Start(string luaJitPath, string workerScriptPath, string pobSourceDirectory, ILogger logger)
    {
        var startInfo = new ProcessStartInfo(luaJitPath)
        {
            WorkingDirectory = pobSourceDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        startInfo.ArgumentList.Add(workerScriptPath);

        var process = new Process { StartInfo = startInfo };
        process.ErrorDataReceived += (_, line) =>
        {
            if (line.Data != null) logger.LogDebug("[PoB] {Line}", line.Data);
        };

        try
        {
            process.Start();
        }
        catch (Win32Exception exception)
        {
            process.Dispose();
            throw new PobWorkerException($"Could not start Path of Building: {exception.Message}");
        }

        process.BeginErrorReadLine();
        return new LuaJitPobProcess(process);
    }

    public async Task<string?> ReadLineAsync(CancellationToken cancellationToken) => await process.StandardOutput.ReadLineAsync(cancellationToken);

    public async Task WriteLineAsync(string line)
    {
        await process.StandardInput.WriteAsync(line + "\n");
        await process.StandardInput.FlushAsync();
    }

    public void Dispose()
    {
        try
        {
            process.StandardInput.Close();
            if (!process.WaitForExit(ExitTimeout))
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (IOException)
        {
            // Closing stdin flushes it, which fails when the worker already died. There is nothing left to stop then.
        }

        process.Dispose();
    }
}
