using System.Text;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.ClientLog;

public class LogLineSplitterTests
{
    private readonly LogLineSplitter splitter = new();

    private IEnumerable<string> Push(string text) => splitter.Push(Encoding.UTF8.GetBytes(text));

    [Fact]
    public void WaitsForTheRestOfALine()
    {
        Assert.Empty(Push("first half"));
        Assert.Equal(["first half, second half"], Push(", second half\n"));
    }

    [Fact]
    public void TrimsWindowsLineEndsAndSkipsBlankLines()
    {
        Assert.Equal(["one", "two"], Push("one\r\n\r\ntwo\r\nthree"));
    }

    [Fact]
    public void KeepsACharacterSplitAcrossChunks()
    {
        var bytes = Encoding.UTF8.GetBytes("Mjölnir\n");
        var splitInsideTheO = Array.IndexOf(bytes, (byte)0xC3) + 1;

        Assert.Empty(splitter.Push(bytes.AsSpan(0, splitInsideTheO)));
        Assert.Equal(["Mjölnir"], splitter.Push(bytes.AsSpan(splitInsideTheO)));
    }
}
