namespace Sidekick.Modules.Exellion.UpgradeCheck.PathOfBuilding;

internal sealed record PobRequest(string Cmd)
{
    public int Id { get; init; }

    public string? BuildPath { get; init; }

    public string? ItemText { get; init; }

    public string? Slot { get; init; }

    public static PobRequest Load(string buildPath) => new("load") { BuildPath = buildPath };

    public static PobRequest Compare(string itemText) => new("compare") { ItemText = itemText };

    public static PobRequest Equip(string itemText, string slot) => new("equip") { ItemText = itemText, Slot = slot };
}
