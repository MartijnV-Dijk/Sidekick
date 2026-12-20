using AngleSharp.Dom;
using Bunit;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Tests;

/// <summary>
/// Queries the rendered nodes with AngleSharp directly. bUnit's Find wraps elements in classes built
/// against an older AngleSharp than the one Directory.Packages.props pins for a security fix, and those fail to load.
/// </summary>
internal static class RenderedMarkup
{
    public static IElement Query(this IRenderedFragment fragment, string selector) =>
        fragment.Nodes.QuerySelector(selector) ?? throw new ElementNotFoundException(selector);

    public static IReadOnlyList<IElement> QueryAll(this IRenderedFragment fragment, string selector) =>
        fragment.Nodes.QuerySelectorAll(selector).ToList();
}
