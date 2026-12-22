namespace Sidekick.Modules.Exellion.PriceTags.Tags;

/// <param name="X">The point the tag belongs to, in screen pixels.</param>
/// <param name="Y">The point the tag belongs to, in screen pixels.</param>
/// <param name="Divines">The whole stack's value, or null when poe.ninja has no price.</param>
/// <param name="Text">What the tag shows.</param>
public sealed record PriceTag(int X, int Y, string Name, double? Divines, string Text, PriceTagPlacement Placement = PriceTagPlacement.AbovePoint);
