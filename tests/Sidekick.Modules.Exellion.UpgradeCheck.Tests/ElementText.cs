using System.Text.RegularExpressions;
using AngleSharp.Dom;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests;

internal static partial class ElementText
{
    /// <summary>
    /// The text as a reader sees it, without the line breaks and indentation of the Razor markup.
    /// </summary>
    public static string ReadableText(this IElement element) => Whitespace().Replace(element.TextContent, " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
