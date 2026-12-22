using System.Text.RegularExpressions;
using FuzzySharp;
using Sidekick.Game.ItemDefinitions;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// Finds the item a misread name belongs to, or none when another item is about as close: a wrong price is worse
/// than no price.
/// </summary>
public sealed partial class RewardMatcher(IEnumerable<ItemDefinition> definitions)
{
    private const double MaximumMisreadShare = 0.2;

    /// <summary>
    /// How much further off the second closest name has to be. Storm Rune and Stone Rune are two letters apart, so one
    /// misread letter must not decide between them.
    /// </summary>
    private const int RequiredLead = 2;

    private sealed record Candidate(string Letters, string Numbers, ItemDefinition Definition);

    private readonly List<Candidate> candidates = definitions
        .GroupBy(definition => definition.Name)
        .Select(sameName => sameName.FirstOrDefault(HasPrice) ?? sameName.First())
        .Select(definition => new Candidate(Letters(definition.Name), Numbers(definition.Name), definition))
        .Where(candidate => candidate.Letters.Length > 0)
        .ToList();

    public ItemDefinition? Match(string name)
    {
        var letters = Letters(name);
        var numbers = Numbers(name);
        var maximumDistance = (int)(letters.Length * MaximumMisreadShare);

        var closest = candidates
            .Where(candidate => Math.Abs(candidate.Letters.Length - letters.Length) <= maximumDistance + RequiredLead)
            .Select(candidate => (candidate.Definition, candidate.Numbers, Distance: Levenshtein.EditDistance(candidate.Letters, letters)))
            .Where(match => match.Distance <= maximumDistance + RequiredLead)
            .OrderBy(match => match.Distance)
            .ToList();

        var best = closest.Where(match => match.Numbers == numbers).Take(2).ToList();
        if (best.Count == 0 || best[0].Distance > maximumDistance) return null;
        if (best[0].Distance == 0) return best[0].Definition;

        var isAhead = best.Count == 1 || best[1].Distance - best[0].Distance >= RequiredLead;
        return isAhead ? best[0].Definition : null;
    }

    private static bool HasPrice(ItemDefinition definition) =>
        definition.NinjaExchangeItems is { Count: > 0 } || definition.NinjaStashItems is { Count: > 0 };

    private static string Letters(string name) => NotLetters().Replace(name.ToLowerInvariant(), "");

    /// <summary>
    /// One digit tells a level apart from the next, so every word with a digit has to be read exactly.
    /// </summary>
    private static string Numbers(string name) => string.Join(' ', WordWithDigit().Matches(name.ToLowerInvariant()).Select(match => match.Value));

    [GeneratedRegex("[^a-z]")]
    private static partial Regex NotLetters();

    [GeneratedRegex("[a-z0-9]*[0-9][a-z0-9]*")]
    private static partial Regex WordWithDigit();
}
