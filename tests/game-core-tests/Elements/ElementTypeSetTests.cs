using System.Linq;
using GameCore.Elements;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Elements;

public class ElementTypeSetTests
{
    [Fact]
    public void Game_ContainsExactlyTheSixTypes()
    {
        var names = ElementTypeSet.Game.Types.Select(type => type.Name).OrderBy(name => name);

        Assert.Equal(new[] { "Agua", "Caos", "Fuego", "Hielo", "Planta", "Veneno" }, names);
        Assert.All(ElementTypeSet.Game.Types, type => Assert.True(ElementTypeSet.Game.Contains(type)));
    }

    [Fact]
    public void Game_OnlyChaosIsSpecial()
    {
        var special = ElementTypeSet.Game.Types.Where(ElementTypeSet.Game.IsSpecial);

        Assert.Equal(ElementTypeSet.Chaos, Assert.Single(special));
    }

    [Fact]
    public void ForeignType_DoesNotBelongAndIsNotSpecial()
    {
        var foreign = new ElementType("Prueba", isSpecial: true);

        Assert.False(ElementTypeSet.Game.Contains(foreign));
        Assert.False(ElementTypeSet.Game.IsSpecial(foreign));
    }

    [Fact]
    public void ExtendedSet_ContainsTheNewTypeWithoutAlteringTheGameSet()
    {
        var extra = new ElementType("Prueba");

        var extended = new ElementTypeSet(ElementTypeSet.Game.Types.Append(extra));

        Assert.True(extended.Contains(extra));
        Assert.False(extended.IsSpecial(extra));
        Assert.Equal(7, extended.Types.Count);
        Assert.Equal(6, ElementTypeSet.Game.Types.Count);
        Assert.False(ElementTypeSet.Game.Contains(extra));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ElementType_MissingOrBlankName_RejectsNamingTheData(string? name)
    {
        var error = Assert.Throws<DomainValidationException>(() => new ElementType(name!));

        Assert.Equal("nombre", error.InvalidData);
    }
}
