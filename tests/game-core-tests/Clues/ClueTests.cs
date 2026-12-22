using GameCore.Clues;
using GameCore.Elements;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Clues;

public class ClueTests
{
    [Fact]
    public void ClueOfFaunaOrFlora_IsAcceptedAndKept()
    {
        foreach (var species in new[] { Fauna(), Flora() })
        {
            var clue = new Clue("p-1", species);

            Assert.Equal("p-1", clue.Id);
            Assert.Same(species, clue.Species);
        }
    }

    [Fact]
    public void MissingSpecies_IsRejected()
    {
        var error = Assert.Throws<DomainValidationException>(() => new Clue("p-1", null));

        Assert.Equal("especie", error.InvalidData);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InvalidId_IsRejected(string? id)
    {
        var error = Assert.Throws<DomainValidationException>(() => new Clue(id, Flora()));

        Assert.Equal("identificador", error.InvalidData);
    }

    [Fact]
    public void SameId_IsTheSameClue()
    {
        var first = new Clue("p-1", Fauna());
        var second = new Clue("p-1", Flora());

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentId_IsADifferentClue()
    {
        var species = Flora();
        var first = new Clue("p-1", species);
        var second = new Clue("p-2", species);

        Assert.NotEqual(first, second);
        Assert.False(first == second);
        Assert.True(first != second);
    }

    private static Species Fauna()
    {
        return new Species(
            "e-2",
            "Lobo",
            SpeciesCategory.Fauna,
            new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
            new BaseValues(50, 12, 8, 10));
    }

    private static Species Flora()
    {
        return new Species("e-1", "Helecho", SpeciesCategory.Flora);
    }
}
