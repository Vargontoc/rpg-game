using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.Validation;

public class GuardTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RequiredText_MissingOrBlank_RejectsNamingTheData(string? value)
    {
        var error = Assert.Throws<DomainValidationException>(() => Guard.RequiredText(value, "nombre"));

        Assert.Equal("nombre", error.InvalidData);
    }

    [Fact]
    public void RequiredText_WithContent_ReturnsIt()
    {
        Assert.Equal("Lobo", Guard.RequiredText("Lobo", "nombre"));
    }

    [Fact]
    public void Required_MissingReference_RejectsNamingTheData()
    {
        var error = Assert.Throws<DomainValidationException>(() => Guard.Required((string?)null, "especie"));

        Assert.Equal("especie", error.InvalidData);
    }

    [Fact]
    public void Required_MissingValue_RejectsNamingTheData()
    {
        var error = Assert.Throws<DomainValidationException>(() => Guard.Required((int?)null, "defensa"));

        Assert.Equal("defensa", error.InvalidData);
    }

    [Fact]
    public void Required_Present_ReturnsIt()
    {
        var reference = new object();

        Assert.Same(reference, Guard.Required(reference, "especie"));
        Assert.Equal(0, Guard.Required((int?)0, "defensa"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void InRange_AtTheLimits_ReturnsValue(int value)
    {
        Assert.Equal(value, Guard.InRange(value, "hambre", 0, 100));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void InRange_OutsideTheLimits_RejectsNamingTheData(int value)
    {
        var error = Assert.Throws<DomainValidationException>(() => Guard.InRange(value, "hambre", 0, 100));

        Assert.Equal("hambre", error.InvalidData);
    }

    [Fact]
    public void InRange_WithoutMaximum_AcceptsLargeValue()
    {
        Assert.Equal(int.MaxValue, Guard.InRange(int.MaxValue, "ataque", 0));
    }

    [Fact]
    public void InRange_WithoutMaximum_StillRejectsBelowMinimum()
    {
        var error = Assert.Throws<DomainValidationException>(() => Guard.InRange(-1, "ataque", 0));

        Assert.Equal("ataque", error.InvalidData);
    }
}
