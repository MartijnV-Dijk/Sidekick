using Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;
using Xunit;

namespace Sidekick.Modules.Exellion.PriceTags.Tests.Runeshapes;

/// <summary>
/// A theory that reads text with Windows, skipped where Windows can't.
/// </summary>
public sealed class TextRecognitionTheoryAttribute : TheoryAttribute
{
    public TextRecognitionTheoryAttribute()
    {
        if (!OperatingSystem.IsWindows() || WindowsTextRecognizer.CreateEngine() == null) Skip = "This PC has no Windows text recognition";
    }
}
