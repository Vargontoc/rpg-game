using GameCore.Bonds;
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.Players;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Bonds;

public class BondTests
{
    [Fact]
    public void ValidData_IsAcceptedAndKept()
    {
        var player = NewPlayer();
        var creature = NewCreature();

        var bond = new Bond(player, creature, 40, DomesticationState.Wild);

        Assert.Same(player, bond.Player);
        Assert.Same(creature, bond.Creature);
        Assert.Equal(40, bond.Value);
        Assert.Equal(DomesticationState.Wild, bond.State);
    }

    [Fact]
    public void MissingPlayerOrCreature_IsRejected()
    {
        AssertRejected(() => new Bond(null, NewCreature(), 40, DomesticationState.Wild), "jugador");
        AssertRejected(() => new Bond(NewPlayer(), null, 40, DomesticationState.Wild), "criatura");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void LimitValue_IsAccepted(int value)
    {
        Assert.Equal(value, NewBond(value).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(101)]
    public void InvalidValue_IsRejected(int? value)
    {
        AssertRejected(() => new Bond(NewPlayer(), NewCreature(), value, DomesticationState.Wild), "valor");
    }

    [Theory]
    [InlineData(DomesticationState.Wild)]
    [InlineData(DomesticationState.Domesticated)]
    public void ValidState_IsAcceptedWithAnyValue(DomesticationState state)
    {
        var bond = new Bond(NewPlayer(), NewCreature(), 0, state);

        Assert.Equal(state, bond.State);
        Assert.Equal(0, bond.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData((DomesticationState)2)]
    public void InvalidState_IsRejected(DomesticationState? state)
    {
        AssertRejected(() => new Bond(NewPlayer(), NewCreature(), 40, state), "estado");
    }

    [Fact]
    public void ChangeValue_DoesNotChangeState()
    {
        var bond = NewBond(40);

        bond.ChangeValue(100);

        Assert.Equal(100, bond.Value);
        Assert.Equal(DomesticationState.Wild, bond.State);
    }

    [Fact]
    public void ChangeState_DoesNotChangeValue()
    {
        var bond = NewBond(40);

        bond.ChangeState(DomesticationState.Domesticated);

        Assert.Equal(DomesticationState.Domesticated, bond.State);
        Assert.Equal(40, bond.Value);
    }

    [Fact]
    public void RejectedChange_KeepsPreviousData()
    {
        var bond = NewBond(40);

        AssertRejected(() => bond.ChangeValue(101), "valor");
        AssertRejected(() => bond.ChangeValue(null), "valor");
        AssertRejected(() => bond.ChangeState((DomesticationState)2), "estado");
        AssertRejected(() => bond.ChangeState(null), "estado");

        Assert.Equal(40, bond.Value);
        Assert.Equal(DomesticationState.Wild, bond.State);
    }

    private static Bond NewBond(int value)
    {
        return new Bond(NewPlayer(), NewCreature(), value, DomesticationState.Wild);
    }

    private static Player NewPlayer()
    {
        return new Player("j-1", new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25));
    }

    private static Creature NewCreature()
    {
        var species = new Species(
            "e-2", "Lobo", SpeciesCategory.Fauna,
            new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
            new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));

        return new Creature("c-1", species, new CombatAttributes(50, 50, 12, 8, 10));
    }

    private static void AssertRejected(System.Action action, string dataName)
    {
        var error = Assert.Throws<DomainValidationException>(action);

        Assert.Equal(dataName, error.InvalidData);
    }
}
