using System.Globalization;
using System.Text.RegularExpressions;
using FuzzySharp;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes;

/// <summary>
/// Finds the rewards among the words read from the Runeshape Combinations window. Each reward ends at the same right
/// edge and starts with its count, such as "2x Armourer's Scrap". Rune icons left of it can read as stray words.
/// </summary>
public static partial class RuneshapeWindowReader
{
    private const string TitleWord = "runeshape";

    /// <summary>
    /// The title is handwritten and often misread, for example as "Ruweshape".
    /// </summary>
    private const int MaximumTitleMisreads = 3;

    private sealed record Line(IReadOnlyList<RecognizedWord> Words)
    {
        public double Right => Words[^1].Right;

        public double Height => Words.Max(word => word.Height);

        public double CenterY => Words.Average(word => word.CenterY);

        public int CountIndex => Words.Take(Words.Count - 1).ToList().FindLastIndex(word => Count().IsMatch(word.Text));
    }

    /// <returns>The rewards from top to bottom, or none when the words are not from this window.</returns>
    public static IReadOnlyList<RuneshapeReward> Read(IReadOnlyList<RecognizedWord> words)
    {
        var title = words.FirstOrDefault(IsTitle);
        if (title == null) return [];

        var lines = Lines(words.Where(word => word.Top > title.Bottom));
        var countedLines = lines.Where(line => line.CountIndex >= 0).ToList();
        if (countedLines.Count == 0) return [];

        var rightEdge = countedLines.Max(line => line.Right);
        return lines.Where(line => rightEdge - line.Right <= line.Height && line.Right - rightEdge <= line.Height).Select(Reward).ToList();
    }

    private static bool IsTitle(RecognizedWord word) =>
        Levenshtein.EditDistance(TitleWord, word.Text.ToLowerInvariant()) <= MaximumTitleMisreads;

    private static List<Line> Lines(IEnumerable<RecognizedWord> words)
    {
        var lines = new List<List<RecognizedWord>>();
        foreach (var word in words.OrderBy(word => word.CenterY))
        {
            var isSameLine = lines.Count > 0 && word.CenterY - lines[^1].Average(other => other.CenterY) <= word.Height / 2;
            if (isSameLine) lines[^1].Add(word);
            else lines.Add([word]);
        }

        return lines.Select(line => new Line(line.OrderBy(word => word.Left).ToList())).ToList();
    }

    private static RuneshapeReward Reward(Line line)
    {
        var countIndex = line.CountIndex;
        int? count = countIndex < 0 ? null : ReadCount(line.Words[countIndex].Text);
        return new RuneshapeReward(string.Join(' ', line.Words.Skip(countIndex + 1).Select(word => word.Text)), count, line.CenterY);
    }

    /// <summary>
    /// The game's 1 looks like a small capital I, so "1x" often reads as "IX" or "lx".
    /// </summary>
    private static int? ReadCount(string text)
    {
        var digits = OneLookalike().Replace(text[..^1], "1");
        return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var count) && count > 0 ? count : null;
    }

    [GeneratedRegex("^[0-9Il|]{1,4}[xX]$")]
    private static partial Regex Count();

    [GeneratedRegex("[Il|]")]
    private static partial Regex OneLookalike();
}
