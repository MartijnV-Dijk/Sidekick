using Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;
using Xunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests.PathOfBuilding;

public sealed class PobDirectoryTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("pob-directory-").FullName;

    [Fact]
    public void FindsThePobFolderOfAParentDirectory()
    {
        Directory.CreateDirectory(Path.Combine(root, "pob"));
        File.WriteAllText(Path.Combine(root, "pob", "worker.lua"), "");
        var deepFolder = Directory.CreateDirectory(Path.Combine(root, "src", "app", "bin", "Debug")).FullName;

        Assert.Equal(Path.Combine(root, "pob"), PobDirectory.Find(deepFolder));
    }

    [Fact]
    public void IgnoresAPobFolderWithoutTheWorker()
    {
        Directory.CreateDirectory(Path.Combine(root, "pob"));

        Assert.Null(PobDirectory.Find(root));
    }

    public void Dispose() => Directory.Delete(root, recursive: true);
}
