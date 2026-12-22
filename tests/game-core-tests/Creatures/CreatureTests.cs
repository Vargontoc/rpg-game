using System.Linq;
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Creatures;

public class CreatureTests
{
    [Fact]
    public void ValidCreature_IsAcceptedAndKept()
    {
        var species = Fauna(ElementTypeSet.Ice);
        var attributes = Attributes();

        var creature = new Creature("c-1", species, attributes);

        Assert.Equal("c-1", creature.Id);
        Assert.Same(species, creature.Species);
        Assert.Equal(attributes, creature.Attributes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InvalidId_IsRejected(string? id)
    {
        var error = Assert.Throws<DomainValidationException>(
            () => new Creature(id, Fauna(ElementTypeSet.Ice), Attributes()));

        Assert.Equal("identificador", error.InvalidData);
    }

    [Fact]
    public void FloraOrMissingSpecies_IsRejected()
    {
        var flora = new Species("e-1", "Helecho", SpeciesCategory.Flora);

        foreach (var species in new[] { flora, null })
        {
            var error = Assert.Throws<DomainValidationException>(
                () => new Creature("c-1", species, Attributes()));

            Assert.Equal("especie", error.InvalidData);
        }
    }

    [Fact]
    public void MissingAttributes_AreRejected()
    {
        var error = Assert.Throws<DomainValidationException>(
            () => new Creature("c-1", Fauna(ElementTypeSet.Ice), null));

        Assert.Equal("atributos de combate", error.InvalidData);
    }

    [Fact]
    public void SameId_IsTheSameCreature()
    {
        var species = Fauna(ElementTypeSet.Ice);
        var healthy = new Creature("c-1", species, Attributes(currentHealth: 50));
        var hurt = new Creature("c-1", species, Attributes(currentHealth: 10));

        Assert.Equal(healthy, hurt);
        Assert.True(healthy == hurt);
        Assert.False(healthy != hurt);
        Assert.Equal(healthy.GetHashCode(), hurt.GetHashCode());
    }

    [Fact]
    public void DifferentId_IsADifferentCreature()
    {
        var species = Fauna(ElementTypeSet.Ice);
        var first = new Creature("c-1", species, Attributes());
        var second = new Creature("c-2", species, Attributes());

        Assert.NotEqual(first, second);
        Assert.False(first == second);
        Assert.True(first != second);
    }

    [Fact]
    public void AttributesDifferentFromBaseValues_AreAcceptedAndKept()
    {
        var creature = new Creature("c-1", Fauna(ElementTypeSet.Ice), new CombatAttributes(50, 50, 14, 8, 9));

        Assert.Equal(14, creature.Attributes.Attack);
        Assert.Equal(9, creature.Attributes.Speed);
    }

    [Fact]
    public void ChangingOneCreature_DoesNotAffectOthersNorBaseValues()
    {
        var species = Fauna(ElementTypeSet.Ice);
        var shared = Attributes(currentHealth: 50);
        var first = new Creature("c-1", species, shared);
        var second = new Creature("c-2", species, shared);

        first.ChangeAttributes(Attributes(currentHealth: 10));

        Assert.Equal(10, first.Attributes.CurrentHealth);
        Assert.Equal(50, second.Attributes.CurrentHealth);
        Assert.Equal(new BaseValues(50, 12, 8, 10), species.BaseValues);
    }

    [Fact]
    public void RejectedChange_KeepsPreviousAttributes()
    {
        var creature = new Creature("c-1", Fauna(ElementTypeSet.Ice), Attributes(currentHealth: 30));

        var tooHealthy = Assert.Throws<DomainValidationException>(
            () => creature.ChangeAttributes(new CombatAttributes(51, 50, 99, 99, 99)));
        var missing = Assert.Throws<DomainValidationException>(() => creature.ChangeAttributes(null));

        Assert.Equal("vida actual", tooHealthy.InvalidData);
        Assert.Equal("atributos de combate", missing.InvalidData);
        Assert.Equal(Attributes(currentHealth: 30), creature.Attributes);
    }

    [Fact]
    public void ElementTypes_AreThoseOfTheSpecies()
    {
        var poison = new Creature("c-1", Fauna(ElementTypeSet.Poison), Attributes());
        var dual = new Creature("c-2", Fauna(ElementTypeSet.Water, ElementTypeSet.Ice), Attributes());

        Assert.Equal(new[] { ElementTypeSet.Poison }, poison.ElementTypes.Types);
        Assert.Equal(
            new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Water, ElementTypeSet.Ice),
            dual.ElementTypes);
    }

    [Fact]
    public void ChaosCreature_KeepsItsConcreteTypeApartFromSpeciesTypes()
    {
        var species = Fauna(ElementTypeSet.Chaos);
        var fire = new Creature("c-1", species, Attributes(), ElementTypeSet.Fire);
        var ice = new Creature("c-2", species, Attributes(), ElementTypeSet.Ice);

        Assert.Equal(ElementTypeSet.Fire, fire.ConcreteType);
        Assert.Equal(ElementTypeSet.Ice, ice.ConcreteType);
        Assert.Equal(new[] { ElementTypeSet.Chaos }, fire.ElementTypes.Types);
    }

    [Fact]
    public void ChaosCreature_WithoutValidConcreteType_IsRejected()
    {
        var species = Fauna(ElementTypeSet.Chaos);

        foreach (var concreteType in new[] { null, ElementTypeSet.Chaos, new ElementType("Ajeno") })
        {
            var error = Assert.Throws<DomainValidationException>(
                () => new Creature("c-1", species, Attributes(), concreteType));

            Assert.Equal("tipo concreto", error.InvalidData);
        }
    }

    [Fact]
    public void ChaosCreature_AcceptsNonSpecialTypeOfAnExtendedSet()
    {
        var extra = new ElementType("Prueba");
        var extended = new ElementTypeSet(ElementTypeSet.Game.Types.Append(extra));

        var creature = new Creature("c-1", Fauna(ElementTypeSet.Chaos), Attributes(), extra, extended);

        Assert.Equal(extra, creature.ConcreteType);
    }

    [Fact]
    public void NonChaosCreature_RejectsConcreteType()
    {
        var species = Fauna(ElementTypeSet.Water);

        var error = Assert.Throws<DomainValidationException>(
            () => new Creature("c-1", species, Attributes(), ElementTypeSet.Fire));

        Assert.Equal("tipo concreto", error.InvalidData);
        Assert.Null(new Creature("c-1", species, Attributes()).ConcreteType);
    }

    [Fact]
    public void ChangingAttributes_KeepsConcreteType()
    {
        var creature = new Creature("c-1", Fauna(ElementTypeSet.Chaos), Attributes(), ElementTypeSet.Fire);

        creature.ChangeAttributes(Attributes(currentHealth: 10));

        Assert.Equal(ElementTypeSet.Fire, creature.ConcreteType);
    }

    private static Species Fauna(params ElementType[] types)
    {
        return new Species(
            "e-2",
            "Lobo",
            SpeciesCategory.Fauna,
            new ElementTypeCombination(ElementTypeSet.Game, types),
            new BaseValues(50, 12, 8, 10));
    }

    private static CombatAttributes Attributes(int currentHealth = 50)
    {
        return new CombatAttributes(currentHealth, 50, 12, 8, 10);
    }
}
