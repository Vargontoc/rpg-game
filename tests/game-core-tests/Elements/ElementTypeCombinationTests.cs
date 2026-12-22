using GameCore.Elements;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Elements;

public class ElementTypeCombinationTests
{
    private static readonly ElementTypeSet Game = ElementTypeSet.Game;

    [Fact]
    public void SingleType_IsAcceptedAndKept()
    {
        Assert.Equal(ElementTypeSet.Ice, Assert.Single(Combine(ElementTypeSet.Ice).Types));
        Assert.Equal(ElementTypeSet.Chaos, Assert.Single(Combine(ElementTypeSet.Chaos).Types));
    }

    [Fact]
    public void TwoTypes_AreAcceptedAndKept()
    {
        var combination = Combine(ElementTypeSet.Fire, ElementTypeSet.Poison);

        Assert.Equal(2, combination.Types.Count);
        Assert.Contains(ElementTypeSet.Fire, combination.Types);
        Assert.Contains(ElementTypeSet.Poison, combination.Types);
    }

    [Fact]
    public void NoTypes_AreRejected()
    {
        AssertRejected();
    }

    [Fact]
    public void ThreeTypes_AreRejected()
    {
        AssertRejected(ElementTypeSet.Fire, ElementTypeSet.Water, ElementTypeSet.Plant);
    }

    [Fact]
    public void RepeatedType_IsRejected()
    {
        AssertRejected(ElementTypeSet.Water, ElementTypeSet.Water);
    }

    [Fact]
    public void ChaosWithAnotherType_IsRejectedInAnyOrder()
    {
        AssertRejected(ElementTypeSet.Chaos, ElementTypeSet.Fire);
        AssertRejected(ElementTypeSet.Fire, ElementTypeSet.Chaos);
    }

    [Fact]
    public void ForeignType_IsRejected()
    {
        AssertRejected(new ElementType("Prueba"));
    }

    [Fact]
    public void MissingType_IsRejected()
    {
        AssertRejected(ElementTypeSet.Fire, null!);
    }

    [Fact]
    public void SameTypesInDifferentOrder_AreEqual()
    {
        var first = Combine(ElementTypeSet.Fire, ElementTypeSet.Water);
        var second = Combine(ElementTypeSet.Water, ElementTypeSet.Fire);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentTypes_AreNotEqual()
    {
        var first = Combine(ElementTypeSet.Fire, ElementTypeSet.Water);
        var second = Combine(ElementTypeSet.Fire, ElementTypeSet.Ice);

        Assert.NotEqual(first, second);
    }

    private static ElementTypeCombination Combine(params ElementType[] types) =>
        new ElementTypeCombination(Game, types);

    private static void AssertRejected(params ElementType[] types)
    {
        var error = Assert.Throws<DomainValidationException>(() => Combine(types));

        Assert.Equal("tipos elementales", error.InvalidData);
    }
}
