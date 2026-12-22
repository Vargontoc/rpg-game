using System;
using System.Linq;
using GameCore.Elements;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.SpeciesModel;

public class SpeciesTests
{
    [Fact]
    public void ValidFlora_IsAcceptedAndKept()
    {
        var species = new Species("e-1", "Helecho", SpeciesCategory.Flora);

        Assert.Equal("e-1", species.Id);
        Assert.Equal("Helecho", species.Name);
        Assert.Equal(SpeciesCategory.Flora, species.Category);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InvalidId_IsRejected(string? id)
    {
        AssertRejected(id, "Helecho", SpeciesCategory.Flora, "identificador");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InvalidName_IsRejected(string? name)
    {
        AssertRejected("e-1", name, SpeciesCategory.Flora, "nombre");
    }

    [Theory]
    [InlineData(null)]
    [InlineData((SpeciesCategory)(-1))]
    [InlineData((SpeciesCategory)2)]
    public void InvalidCategory_IsRejected(SpeciesCategory? category)
    {
        AssertRejected("e-1", "Helecho", category, "categoría");
    }

    [Fact]
    public void SameId_IsTheSameSpecies()
    {
        var first = new Species("e-1", "Helecho", SpeciesCategory.Flora);
        var second = new Species("e-1", "Musgo", SpeciesCategory.Flora);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentId_IsADifferentSpecies()
    {
        var first = new Species("e-1", "Helecho", SpeciesCategory.Flora);
        var second = new Species("e-2", "Helecho", SpeciesCategory.Flora);

        Assert.NotEqual(first, second);
        Assert.False(first == second);
        Assert.True(first != second);
    }

    [Fact]
    public void ValidFauna_IsAcceptedAndKept()
    {
        var species = Fauna(Combination(ElementTypeSet.Ice), new BaseValues(50, 12, 8, 10));

        Assert.Equal(SpeciesCategory.Fauna, species.Category);
        Assert.Equal(new[] { ElementTypeSet.Ice }, species.ElementTypes!.Types);
        Assert.Equal(50, species.BaseValues!.MaxHealth);
        Assert.Equal(12, species.BaseValues.Attack);
        Assert.Equal(8, species.BaseValues.Defense);
        Assert.Equal(10, species.BaseValues.Speed);
    }

    [Fact]
    public void FaunaWithTwoTypesOrOnlyChaos_IsAcceptedAndKept()
    {
        var dual = Fauna(Combination(ElementTypeSet.Fire, ElementTypeSet.Poison), ValidBaseValues());
        var chaos = Fauna(Combination(ElementTypeSet.Chaos), ValidBaseValues());

        Assert.Equal(Combination(ElementTypeSet.Poison, ElementTypeSet.Fire), dual.ElementTypes);
        Assert.Equal(new[] { ElementTypeSet.Chaos }, chaos.ElementTypes!.Types);
    }

    [Fact]
    public void FaunaWithoutTypes_IsRejected()
    {
        AssertRejected(() => Fauna(null, ValidBaseValues()), "tipos elementales");
    }

    [Fact]
    public void FaunaWithInvalidTypes_IsRejected()
    {
        var invalid = new[]
        {
            Array.Empty<ElementType>(),
            new[] { ElementTypeSet.Fire, ElementTypeSet.Water, ElementTypeSet.Plant },
            new[] { ElementTypeSet.Water, ElementTypeSet.Water },
            new[] { ElementTypeSet.Chaos, ElementTypeSet.Fire },
            new[] { new ElementType("Ajeno") },
        };

        foreach (var types in invalid)
        {
            AssertRejected(() => Fauna(Combination(types), ValidBaseValues()), "tipos elementales");
        }
    }

    [Fact]
    public void FaunaWithoutBaseValues_IsRejected()
    {
        AssertRejected(() => Fauna(Combination(ElementTypeSet.Ice), null), "valores base");
    }

    [Theory]
    [InlineData(null, 12, 8, 10, "vida máxima")]
    [InlineData(50, null, 8, 10, "ataque")]
    [InlineData(50, 12, null, 10, "defensa")]
    [InlineData(50, 12, 8, null, "velocidad")]
    [InlineData(0, 12, 8, 10, "vida máxima")]
    [InlineData(50, -1, 8, 10, "ataque")]
    [InlineData(50, 12, -1, 10, "defensa")]
    [InlineData(50, 12, 8, -1, "velocidad")]
    public void FaunaWithMissingOrInvalidBaseValue_IsRejected(
        int? maxHealth, int? attack, int? defense, int? speed, string dataName)
    {
        AssertRejected(
            () => Fauna(Combination(ElementTypeSet.Ice), new BaseValues(maxHealth, attack, defense, speed)),
            dataName);
    }

    [Fact]
    public void FaunaWithMinimumBaseValues_IsAccepted()
    {
        var species = Fauna(Combination(ElementTypeSet.Ice), new BaseValues(1, 0, 0, 0));

        Assert.Equal(new BaseValues(1, 0, 0, 0), species.BaseValues);
    }

    [Fact]
    public void FloraWithoutFaunaData_HasNoTypesNorBaseValues()
    {
        var species = new Species("e-1", "Helecho", SpeciesCategory.Flora);

        Assert.Null(species.ElementTypes);
        Assert.Null(species.BaseValues);
    }

    [Fact]
    public void FloraWithTypes_IsRejected()
    {
        AssertRejected(
            () => new Species("e-1", "Helecho", SpeciesCategory.Flora, Combination(ElementTypeSet.Plant)),
            "tipos elementales");
    }

    [Fact]
    public void FloraWithBaseValues_IsRejected()
    {
        AssertRejected(
            () => new Species("e-1", "Helecho", SpeciesCategory.Flora, baseValues: new BaseValues(1, 5, 0, 0)),
            "valores base");
    }

    [Fact]
    public void FaunaWithTypeFromExtendedSet_IsAccepted()
    {
        var extra = new ElementType("Prueba");
        var extended = new ElementTypeSet(ElementTypeSet.Game.Types.Append(extra));

        var single = Fauna(new ElementTypeCombination(extended, extra), ValidBaseValues());
        var dual = Fauna(new ElementTypeCombination(extended, extra, ElementTypeSet.Fire), ValidBaseValues());

        Assert.Equal(new[] { extra }, single.ElementTypes!.Types);
        Assert.Contains(extra, dual.ElementTypes!.Types);
    }

    private static ElementTypeCombination Combination(params ElementType[] types)
    {
        return new ElementTypeCombination(ElementTypeSet.Game, types);
    }

    private static BaseValues ValidBaseValues()
    {
        return new BaseValues(50, 12, 8, 10);
    }

    private static Species Fauna(ElementTypeCombination? elementTypes, BaseValues? baseValues)
    {
        return new Species("e-2", "Lobo", SpeciesCategory.Fauna, elementTypes, baseValues);
    }

    private static void AssertRejected(string? id, string? name, SpeciesCategory? category, string dataName)
    {
        AssertRejected(() => new Species(id, name, category), dataName);
    }

    private static void AssertRejected(Func<object> create, string dataName)
    {
        var error = Assert.Throws<DomainValidationException>(create);

        Assert.Equal(dataName, error.InvalidData);
    }
}
