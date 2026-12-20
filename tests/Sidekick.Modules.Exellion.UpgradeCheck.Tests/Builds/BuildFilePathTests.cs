using Sidekick.Modules.Exellion.UpgradeCheck.Builds;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.Builds;

public class BuildFilePathTests
{
    [Theory]
    [InlineData(@"C:\Users\me\Documents\Path of Building (PoE2)\Builds\Monk.xml")]
    [InlineData("D:/builds/monk.XML")]
    public void AcceptsXmlFilesOnADrive(string path)
    {
        Assert.True(BuildFilePath.IsLocalXml(path));
    }

    [Theory]
    [InlineData(@"\\server\share\monk.xml")]
    [InlineData("//server/share/monk.xml")]
    [InlineData(@"C:\builds\monk.txt")]
    [InlineData("monk.xml")]
    [InlineData("C:monk.xml")]
    public void RejectsEverythingElse(string path)
    {
        Assert.False(BuildFilePath.IsLocalXml(path));
    }
}
