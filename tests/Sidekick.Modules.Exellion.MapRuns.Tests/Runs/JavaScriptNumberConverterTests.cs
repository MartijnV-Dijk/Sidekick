using System.Text.Json;
using Sidekick.Modules.Exellion.MapRuns.Runs;
using Xunit;

namespace Sidekick.Modules.Exellion.MapRuns.Tests.Runs;

public class JavaScriptNumberConverterTests
{
    [Theory]
    [InlineData(0.01, "0.01")]
    [InlineData(412.5, "412.5")]
    [InlineData(100, "100")]
    [InlineData(0.000025, "0.000025")]
    [InlineData(-0.00002, "-0.00002")]
    [InlineData(0.000001, "0.000001")]
    [InlineData(1e-7, "1e-7")]
    [InlineData(1.5e-7, "1.5e-7")]
    [InlineData(1.5e20, "150000000000000000000")]
    [InlineData(1e21, "1e+21")]
    public void WritesNumbersAsJavaScriptDoes(double value, string expected) => Assert.Equal(expected, JavaScriptNumberConverter.Format(value));

    [Fact]
    public void ReadsWhatItWrites()
    {
        var json = JsonSerializer.Serialize(new LootCurrency("ex", 0.000025), MapRunStore.JsonOptions);

        Assert.Equal(new LootCurrency("ex", 0.000025), JsonSerializer.Deserialize<LootCurrency>(json, MapRunStore.JsonOptions));
    }
}
