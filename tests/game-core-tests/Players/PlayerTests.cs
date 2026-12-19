using GameCore.Bonds;
using GameCore.Clues;
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.KnowledgeModel;
using GameCore.Players;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Players;

public class PlayerTests
{
    [Fact]
    public void ValidData_IsAcceptedAndKept()
    {
        var attributes = AttributesWithHunger(10);

        var player = new Player("j-1", attributes);

        Assert.Equal("j-1", player.Id);
        Assert.Equal(attributes, player.Attributes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InvalidId_IsRejected(string? id)
    {
        AssertRejected(() => new Player(id, AttributesWithHunger(10)), "identificador");
    }

    [Fact]
    public void MissingAttributes_AreRejected()
    {
        AssertRejected(() => new Player("j-1", null), "atributos del jugador");
    }

    [Fact]
    public void SameId_IsSamePlayer()
    {
        var first = new Player("j-1", AttributesWithHunger(10));
        var second = new Player("j-1", AttributesWithHunger(50));

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentId_IsDifferentPlayer()
    {
        var first = new Player("j-1", AttributesWithHunger(10));
        var second = new Player("j-2", AttributesWithHunger(10));

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void ChangeAttributes_ReplacesThem()
    {
        var player = new Player("j-1", AttributesWithHunger(10));

        player.ChangeAttributes(AttributesWithHunger(50));

        Assert.Equal(AttributesWithHunger(50), player.Attributes);
    }

    [Fact]
    public void RejectedChange_KeepsPreviousAttributes()
    {
        var player = new Player("j-1", AttributesWithHunger(10));

        AssertRejected(() => player.ChangeAttributes(AttributesWithHunger(101)), "hambre");
        AssertRejected(() => player.ChangeAttributes(null), "atributos del jugador");

        Assert.Equal(AttributesWithHunger(10), player.Attributes);
    }

    [Fact]
    public void KnowledgeOfAnotherSpecies_IsAddedAlongside()
    {
        var player = NewPlayer();
        var first = new Knowledge(Flora("e-1"), KnowledgeLevel.Sighted);
        var second = new Knowledge(Flora("e-2"), KnowledgeLevel.Studied);

        player.AddKnowledge(first);
        player.AddKnowledge(second);

        Assert.Equal(2, player.RegisteredKnowledge.Count);
        Assert.Same(first, player.GetKnowledge(Flora("e-1")));
        Assert.Same(second, player.GetKnowledge(Flora("e-2")));
    }

    [Fact]
    public void DuplicatedKnowledge_IsRejectedAndExistingKept()
    {
        var player = NewPlayer();
        var existing = new Knowledge(Flora("e-1"), KnowledgeLevel.Studying, 20);
        player.AddKnowledge(existing);

        AssertRejected(
            () => player.AddKnowledge(new Knowledge(Flora("e-1"), KnowledgeLevel.Studied)), "conocimiento");

        Assert.Same(existing, Assert.Single(player.RegisteredKnowledge));
        Assert.Equal(KnowledgeLevel.Studying, existing.Level);
        Assert.Equal(20, existing.StudyPercentage);
    }

    [Fact]
    public void RegisteredKnowledge_IsReturnedWithItsData()
    {
        var species = Flora("e-1");
        var clue = new Clue("p-1", species);
        var knowledge = new Knowledge(species, KnowledgeLevel.Studying, 55);
        knowledge.RegisterClue(clue);
        var player = NewPlayer();
        player.AddKnowledge(knowledge);

        var found = player.GetKnowledge(species);

        Assert.Equal(KnowledgeLevel.Studying, found.Level);
        Assert.Equal(55, found.StudyPercentage);
        Assert.Equal(clue, Assert.Single(found.Clues));
    }

    [Fact]
    public void UnregisteredSpecies_IsUnknownAndNotRegistered()
    {
        var player = NewPlayer();
        var species = Flora("e-1");

        var found = player.GetKnowledge(species);

        Assert.Equal(species, found.Species);
        Assert.Equal(KnowledgeLevel.Unknown, found.Level);
        Assert.Null(found.StudyPercentage);
        Assert.Empty(found.Clues);
        Assert.Empty(player.RegisteredKnowledge);
    }

    [Fact]
    public void KnowledgeCanBeAddedAfterQueryingIt()
    {
        var player = NewPlayer();
        var species = Flora("e-1");
        player.GetKnowledge(species);
        var knowledge = new Knowledge(species, KnowledgeLevel.Sighted);

        player.AddKnowledge(knowledge);

        Assert.Same(knowledge, player.GetKnowledge(species));
    }

    [Fact]
    public void MissingKnowledgeOrSpecies_IsRejected()
    {
        var player = NewPlayer();

        AssertRejected(() => player.AddKnowledge(null), "conocimiento");
        AssertRejected(() => player.GetKnowledge(null), "especie");
        Assert.Empty(player.RegisteredKnowledge);
    }

    [Fact]
    public void NewPlayer_HasNoBonds()
    {
        Assert.Empty(NewPlayer().RegisteredBonds);
    }

    [Fact]
    public void BondWithAnotherCreature_IsAddedAlongside()
    {
        var player = NewPlayer();
        var first = NewBond(player, "c-1");
        var second = NewBond(player, "c-2");

        player.AddBond(first);
        player.AddBond(second);

        Assert.Equal(2, player.RegisteredBonds.Count);
        Assert.Contains(first, player.RegisteredBonds);
        Assert.Contains(second, player.RegisteredBonds);
    }

    [Fact]
    public void DuplicatedBond_IsRejectedAndExistingKept()
    {
        var player = NewPlayer();
        var existing = NewBond(player, "c-1");
        player.AddBond(existing);

        AssertRejected(() => player.AddBond(NewBond(player, "c-1")), "vínculo");

        Assert.Same(existing, Assert.Single(player.RegisteredBonds));
        Assert.Equal(40, existing.Value);
        Assert.Equal(DomesticationState.Wild, existing.State);
    }

    [Fact]
    public void BondOfAnotherPlayer_IsRejected()
    {
        var player = NewPlayer();
        var other = new Player("j-2", AttributesWithHunger(10));

        AssertRejected(() => player.AddBond(NewBond(other, "c-1")), "jugador");

        Assert.Empty(player.RegisteredBonds);
    }

    [Fact]
    public void MissingBond_IsRejected()
    {
        var player = NewPlayer();

        AssertRejected(() => player.AddBond(null), "vínculo");

        Assert.Empty(player.RegisteredBonds);
    }

    [Fact]
    public void ChangingOneBond_DoesNotAffectAnotherOfSameSpecies()
    {
        var player = NewPlayer();
        var first = NewBond(player, "c-1");
        var second = NewBond(player, "c-2");
        player.AddBond(first);
        player.AddBond(second);

        first.ChangeValue(70);

        Assert.Equal(first.Creature.Species, second.Creature.Species);
        Assert.Equal(40, second.Value);
    }

    private static Bond NewBond(Player player, string creatureId)
    {
        var species = new Species(
            "e-2", "Lobo", SpeciesCategory.Fauna,
            new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
            new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));
        var creature = new Creature(creatureId, species, new CombatAttributes(50, 50, 12, 8, 10));

        return new Bond(player, creature, 40, DomesticationState.Wild);
    }

    private static Player NewPlayer()
    {
        return new Player("j-1", AttributesWithHunger(10));
    }

    private static Species Flora(string id)
    {
        return new Species(id, "Helecho", SpeciesCategory.Flora);
    }

    private static PlayerAttributes AttributesWithHunger(int hunger)
    {
        return new PlayerAttributes(80, 100, 40, 60, hunger, 20, 30, 25);
    }

    private static void AssertRejected(System.Action action, string dataName)
    {
        var error = Assert.Throws<DomainValidationException>(action);

        Assert.Equal(dataName, error.InvalidData);
    }
}
