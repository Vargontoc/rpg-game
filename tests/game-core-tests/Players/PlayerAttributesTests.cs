using GameCore.Players;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Players;

public class PlayerAttributesTests
{
    [Fact]
    public void ValidValues_AreAcceptedAndKept()
    {
        var attributes = new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25);

        Assert.Equal(80, attributes.CurrentHealth);
        Assert.Equal(100, attributes.MaxHealth);
        Assert.Equal(40, attributes.CurrentStamina);
        Assert.Equal(60, attributes.MaxStamina);
        Assert.Equal(10, attributes.Hunger);
        Assert.Equal(20, attributes.Thirst);
        Assert.Equal(30, attributes.Fatigue);
        Assert.Equal(25, attributes.Strength);
    }

    [Theory]
    [InlineData(null, 100, 40, 60, 10, 20, 30, 25, "vida actual")]
    [InlineData(80, null, 40, 60, 10, 20, 30, 25, "vida máxima")]
    [InlineData(80, 100, null, 60, 10, 20, 30, 25, "resistencia actual")]
    [InlineData(80, 100, 40, null, 10, 20, 30, 25, "resistencia máxima")]
    [InlineData(80, 100, 40, 60, null, 20, 30, 25, "hambre")]
    [InlineData(80, 100, 40, 60, 10, null, 30, 25, "sed")]
    [InlineData(80, 100, 40, 60, 10, 20, null, 25, "cansancio")]
    [InlineData(80, 100, 40, 60, 10, 20, 30, null, "fuerza")]
    public void MissingValue_IsRejected(
        int? health, int? maxHealth, int? stamina, int? maxStamina,
        int? hunger, int? thirst, int? fatigue, int? strength, string dataName)
    {
        AssertRejected(
            () => new PlayerAttributes(health, maxHealth, stamina, maxStamina, hunger, thirst, fatigue, strength),
            dataName);
    }

    [Fact]
    public void MaxHealthZero_IsRejected()
    {
        AssertRejected(() => new PlayerAttributes(0, 0, 40, 60, 10, 20, 30, 25), "vida máxima");
    }

    [Fact]
    public void MaxStaminaZero_IsRejected()
    {
        AssertRejected(() => new PlayerAttributes(80, 100, 0, 0, 10, 20, 30, 25), "resistencia máxima");
    }

    [Fact]
    public void MaximumsOfOne_AreAccepted()
    {
        var attributes = new PlayerAttributes(1, 1, 1, 1, 10, 20, 30, 25);

        Assert.Equal(1, attributes.MaxHealth);
        Assert.Equal(1, attributes.MaxStamina);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void CurrentHealthOutOfRange_IsRejected(int health)
    {
        AssertRejected(() => new PlayerAttributes(health, 100, 40, 60, 10, 20, 30, 25), "vida actual");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(61)]
    public void CurrentStaminaOutOfRange_IsRejected(int stamina)
    {
        AssertRejected(() => new PlayerAttributes(80, 100, stamina, 60, 10, 20, 30, 25), "resistencia actual");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 60)]
    public void CurrentValuesAtLimit_AreAccepted(int health, int stamina)
    {
        var attributes = new PlayerAttributes(health, 100, stamina, 60, 10, 20, 30, 25);

        Assert.Equal(health, attributes.CurrentHealth);
        Assert.Equal(stamina, attributes.CurrentStamina);
    }

    [Theory]
    [InlineData(-1, 20, 30, "hambre")]
    [InlineData(101, 20, 30, "hambre")]
    [InlineData(10, -1, 30, "sed")]
    [InlineData(10, 101, 30, "sed")]
    [InlineData(10, 20, -1, "cansancio")]
    [InlineData(10, 20, 101, "cansancio")]
    public void NeedOutOfRange_IsRejected(int hunger, int thirst, int fatigue, string dataName)
    {
        AssertRejected(() => new PlayerAttributes(80, 100, 40, 60, hunger, thirst, fatigue, 25), dataName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void NeedsAtLimit_AreAccepted(int need)
    {
        var attributes = new PlayerAttributes(80, 100, 40, 60, need, need, need, 25);

        Assert.Equal(need, attributes.Hunger);
        Assert.Equal(need, attributes.Thirst);
        Assert.Equal(need, attributes.Fatigue);
    }

    [Fact]
    public void NegativeStrength_IsRejected()
    {
        AssertRejected(() => new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, -1), "fuerza");
    }

    [Fact]
    public void ZeroStrength_IsAccepted()
    {
        Assert.Equal(0, new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 0).Strength);
    }

    [Fact]
    public void SameValues_AreEqual()
    {
        var first = new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25);
        var second = new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 26));
    }

    private static void AssertRejected(System.Func<PlayerAttributes> create, string dataName)
    {
        var error = Assert.Throws<DomainValidationException>(() => create());

        Assert.Equal(dataName, error.InvalidData);
    }
}
