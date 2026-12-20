using System.Text;

namespace Sidekick.Modules.Exellion.MapRuns.ClientLog;

/// <summary>
/// Turns chunks of Client.txt into whole lines. Splits on bytes rather than text, so a chunk that ends inside a line
/// or inside a multi-byte character waits for the rest of it.
/// </summary>
internal sealed class LogLineSplitter
{
    private const byte Newline = (byte)'\n';

    private byte[] unfinishedLine = [];

    public IEnumerable<string> Push(ReadOnlySpan<byte> chunk)
    {
        var bytes = unfinishedLine.Length == 0 ? chunk.ToArray() : [.. unfinishedLine, .. chunk];
        var lastNewline = Array.LastIndexOf(bytes, Newline);
        unfinishedLine = bytes[(lastNewline + 1)..];
        if (lastNewline == -1) return [];

        return Encoding.UTF8.GetString(bytes, 0, lastNewline)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
    }
}
