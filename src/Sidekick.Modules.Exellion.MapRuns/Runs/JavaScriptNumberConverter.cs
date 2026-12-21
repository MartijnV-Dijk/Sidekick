using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// Writes a number the way JavaScript's <c>JSON.stringify</c> does, so a line the port writes is the line Exellion
/// would write. .NET switches to an exponent below 0.0001, as in <c>2.5E-05</c>, where JavaScript writes
/// <c>0.000025</c> down to 0.000001. Cheap currency priced in divines lands in that range.
/// </summary>
public sealed class JavaScriptNumberConverter : JsonConverter<double>
{
    private const int SmallestPlainExponent = -6;
    private const int LargestPlainExponent = 21;

    public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetDouble();

    public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options) =>
        writer.WriteRawValue(Format(value), skipInputValidation: true);

    public static string Format(double value)
    {
        var shortest = value.ToString("R", CultureInfo.InvariantCulture);
        var exponentIndex = shortest.IndexOf('E');
        if (exponentIndex < 0) return shortest;

        var sign = shortest.StartsWith('-') ? "-" : "";
        var mantissa = shortest[sign.Length..exponentIndex];
        var exponent = int.Parse(shortest[(exponentIndex + 1)..], CultureInfo.InvariantCulture);
        var digits = mantissa.Replace(".", "");
        var pointPosition = mantissa.Split('.')[0].Length + exponent;

        if (exponent < SmallestPlainExponent || exponent >= LargestPlainExponent)
        {
            var fraction = digits.Length > 1 ? "." + digits[1..] : "";
            var exponentSign = exponent < 0 ? "-" : "+";
            return $"{sign}{digits[0]}{fraction}e{exponentSign}{Math.Abs(exponent)}";
        }

        if (pointPosition <= 0) return $"{sign}0.{new string('0', -pointPosition)}{digits}";
        if (pointPosition >= digits.Length) return $"{sign}{digits}{new string('0', pointPosition - digits.Length)}";
        return $"{sign}{digits[..pointPosition]}.{digits[pointPosition..]}";
    }
}
