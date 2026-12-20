using System.Globalization;

namespace Sidekick.Modules.Exellion.UpgradeCheck.Overlay;

public static class StatFormat
{
    public static string Number(double value) =>
        value.ToString(Math.Abs(value) >= 100 ? "#,0" : "#,0.#", CultureInfo.InvariantCulture);

    public static string Signed(double value) => value > 0 ? "+" + Number(value) : Number(value);
}
