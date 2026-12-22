namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// A reward row as it was read, misread letters included.
/// </summary>
/// <param name="Count">Null when the count could not be read.</param>
/// <param name="CenterY">The middle of the row's text in the image it was read from.</param>
public sealed record RuneshapeReward(string Name, int? Count, double CenterY);
