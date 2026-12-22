using GameCore.Combat;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Combat;

public class CombatAttributesTests
{
    [Fact]
    public void ValidValues_AreAcceptedAndKept()
    {
        var attributes = new CombatAttributes(30, 50, 12, 8, 10);

        Assert.Equal(30, attributes.CurrentHealth);
        Assert.Equal(50, attributes.MaxHealth);
        Assert.Equal(12, attributes.Attack);
        Assert.Equal(8, attributes.Defense);
        Assert.Equal(10, attributes.Speed);
    }

    [Theory]
    [InlineData(null, 50, 12, 8, 10, "vida actual")]
    [InlineData(30, null, 12, 8, 10, "vida máxima")]
    [InlineData(30, 50, null, 8, 10, "ataque")]
    [InlineData(30, 50, 12, null, 10, "defensa")]
    [InlineData(30, 50, 12, 8, null, "velocidad")]
    public void MissingValue_IsRejected(int? current, int? max, int? attack, int? defense, int? speed, string dataName)
    {
        AssertRejected(current, max, attack, defense, speed, dataName);
    }

    [Fact]
    public void MaxHealthZero_IsRejected()
    {
        AssertRejected(0, 0, 12, 8, 10, "vida máxima");
    }

    [Fact]
    public void MaxHealthOne_IsAccepted()
    {
        Assert.Equal(1, new CombatAttributes(1, 1, 12, 8, 10).MaxHealth);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(51)]
    public void CurrentHealthOutOfRange_IsRejected(int current)
    {
        AssertRejected(current, 50, 12, 8, 10, "vida actual");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    public void CurrentHealthAtLimit_IsAccepted(int current)
    {
        Assert.Equal(current, new CombatAttributes(current, 50, 12, 8, 10).CurrentHealth);
    }

    [Theory]
    [InlineData(-1, 8, 10, "ataque")]
    [InlineData(12, -1, 10, "defensa")]
    [InlineData(12, 8, -1, "velocidad")]
    public void NegativeValue_IsRejected(int attack, int defense, int speed, string dataName)
    {
        AssertRejected(30, 50, attack, defense, speed, dataName);
    }

    [Fact]
    public void ZeroAttackDefenseAndSpeed_AreAccepted()
    {
        var attributes = new CombatAttributes(30, 50, 0, 0, 0);

        Assert.Equal(0, attributes.Attack);
        Assert.Equal(0, attributes.Defense);
        Assert.Equal(0, attributes.Speed);
    }

    [Fact]
    public void SeveralInvalidValues_IdentifyTheFirstDetected()
    {
        AssertRejected(30, 50, -1, -1, -1, "ataque");
    }

    [Fact]
    public void SameValues_AreEqual()
    {
        var first = new CombatAttributes(30, 50, 12, 8, 10);
        var second = new CombatAttributes(30, 50, 12, 8, 10);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, new CombatAttributes(30, 50, 12, 8, 11));
    }

    private static void AssertRejected(int? current, int? max, int? attack, int? defense, int? speed, string dataName)
    {
        var error = Assert.Throws<DomainValidationException>(
            () => new CombatAttributes(current, max, attack, defense, speed));

        Assert.Equal(dataName, error.InvalidData);
    }
}
