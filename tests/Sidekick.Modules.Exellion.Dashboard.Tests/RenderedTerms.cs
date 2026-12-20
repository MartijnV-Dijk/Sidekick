using AngleSharp.Dom;
using Bunit;
using Sidekick.Modules.Exellion.Testing;

namespace Sidekick.Modules.Exellion.Dashboard.Tests;

internal static class RenderedTerms
{
    /// <summary>
    /// The value shown next to a label in a description list, like the number under "Maps run".
    /// </summary>
    public static IReadOnlyList<string> ValuesOf(this IRenderedFragment fragment, string label) => fragment
        .QueryAll("dt")
        .Where(term => term.ReadableText() == label)
        .Select(term => term.NextElementSibling!.ReadableText())
        .ToList();

    public static string ValueOf(this IRenderedFragment fragment, string label) => fragment.ValuesOf(label).Single();

    public static IElement ElementWithText(this IRenderedFragment fragment, string selector, string text) =>
        fragment.QueryAll(selector).Single(element => element.ReadableText() == text);
}
