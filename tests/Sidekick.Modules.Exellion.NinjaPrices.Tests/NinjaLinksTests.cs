using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Ninja;
using Xunit;

namespace Sidekick.Modules.Exellion.NinjaPrices.Tests;

public class NinjaLinksTests
{
    private static ItemDefinition Unique(string name, string baseType) => new()
    {
        Name = name,
        TradeItems = [new TradeItem { Name = name, Type = baseType, IsUnique = true }],
    };

    private static ItemDefinition Base(string type) => new()
    {
        Name = type,
        TradeItems = [new TradeItem { Type = type }],
    };

    private static NinjaStashItem StashItem(string detailsId, string name, string baseType, string? variant = null) => new()
    {
        DetailsId = detailsId,
        Type = "UniqueAccessories",
        Name = name,
        BaseType = baseType,
        Variant = variant,
    };

    private static NinjaExchangeItem ExchangeItem(string detailsId, string name) => new()
    {
        DetailsId = detailsId,
        Type = "Forgemarks",
        Name = name,
        TradeId = detailsId,
    };

    [Fact]
    public void LinksAUniqueByItsNameAndBaseType()
    {
        var fellflight = Unique("Fellflight", "Stellar Amulet");
        var entry = StashItem("fellflight-stellar-amulet", "Fellflight", "Stellar Amulet");

        NinjaLinks.Fill([fellflight, Base("Stellar Amulet")], [], [entry]);

        Assert.Equal([entry], fellflight.NinjaStashItems);
    }

    [Fact]
    public void LinksEachBaseOfAUniqueToItsOwnDefinition()
    {
        var agnar = Unique("Agnar", "Vampiric Longsword");
        var runemasteredAgnar = Unique("Agnar", "Runemastered Vampiric Longsword");
        var runemasteredEntry = StashItem("agnar-runemastered-vampiric-longsword", "Agnar", "Runemastered Vampiric Longsword");

        NinjaLinks.Fill([agnar, runemasteredAgnar], [], [runemasteredEntry]);

        Assert.Null(agnar.NinjaStashItems);
        Assert.Equal([runemasteredEntry], runemasteredAgnar.NinjaStashItems);
    }

    [Fact]
    public void LinksAPrecursorTabletToItsBaseAndNotToAUniqueOnThatBase()
    {
        var overseerTablet = Base("Overseer Tablet");
        var cruelHegemony = Unique("Cruel Hegemony", "Overseer Tablet");
        var normalTablet = StashItem("overseer-tablet-overseer-tablet-normal", "Overseer Tablet", "Overseer Tablet", "Normal");

        NinjaLinks.Fill([overseerTablet, cruelHegemony], [], [normalTablet]);

        Assert.Equal([normalTablet], overseerTablet.NinjaStashItems);
        Assert.Null(cruelHegemony.NinjaStashItems);
    }

    [Fact]
    public void AddsAMissingVariantBesideTheLinksSidekickHas()
    {
        var linked = StashItem("thunderstep-studded-boots", "Thunderstep", "Studded Boots");
        var thunderstep = Unique("Thunderstep", "Studded Boots");
        thunderstep.NinjaStashItems = [linked];
        var foulborn = StashItem("foulborn-thunderstep-studded-boots", "Thunderstep", "Studded Boots");

        NinjaLinks.Fill([thunderstep], [], [linked, foulborn]);

        Assert.Equal([linked, foulborn], thunderstep.NinjaStashItems);
    }

    [Fact]
    public void LinksAnExchangeItemByName()
    {
        var bloodvial = Base("Bloodvial of Eldra");
        var entry = ExchangeItem("bloodvial-of-eldra", "Bloodvial of Eldra");

        NinjaLinks.Fill([bloodvial], [entry], []);

        Assert.Equal([entry], bloodvial.NinjaExchangeItems);
    }

    [Fact]
    public void LeavesAnEntrySidekickAlreadyLinksAlone()
    {
        var entry = ExchangeItem("head-of-the-king", "Head of the King");
        var fragment = Base("Head of the King");
        fragment.NinjaExchangeItems = [entry];
        var sameName = Base("Head of the King");

        NinjaLinks.Fill([fragment, sameName], [entry], []);

        Assert.Equal([entry], fragment.NinjaExchangeItems);
        Assert.Null(sameName.NinjaExchangeItems);
    }
}
