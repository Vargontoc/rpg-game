using System;
using GameCore.Clues;
using GameCore.Elements;
using GameCore.KnowledgeModel;
using GameCore.SpeciesModel;
using GameCore.Validation;
using Xunit;

namespace GameCore.Tests.KnowledgeModel;

public class KnowledgeTests
{
    [Fact]
    public void Levels_AreOrderedFromUnknownToStudied()
    {
        var expected = new[]
        {
            KnowledgeLevel.Unknown,
            KnowledgeLevel.Sighted,
            KnowledgeLevel.Studying,
            KnowledgeLevel.Studied
        };

        // Enum.GetValues devuelve los valores ordenados de menor a mayor.
        Assert.Equal(expected, (KnowledgeLevel[])Enum.GetValues(typeof(KnowledgeLevel)));
    }

    [Fact]
    public void KnowledgeOfFaunaOrFlora_IsAcceptedAndKept()
    {
        foreach (var species in new[] { Fauna(), Flora() })
        {
            var knowledge = new Knowledge(species, KnowledgeLevel.Sighted);

            Assert.Same(species, knowledge.Species);
            Assert.Equal(KnowledgeLevel.Sighted, knowledge.Level);
            Assert.Null(knowledge.StudyPercentage);
        }
    }

    [Fact]
    public void MissingSpecies_IsRejected()
    {
        var error = Assert.Throws<DomainValidationException>(() => new Knowledge(null, KnowledgeLevel.Unknown));

        Assert.Equal("especie", error.InvalidData);
    }

    [Theory]
    [InlineData(null)]
    [InlineData((KnowledgeLevel)(-1))]
    [InlineData((KnowledgeLevel)4)]
    public void MissingOrUndefinedLevel_IsRejected(KnowledgeLevel? level)
    {
        var error = Assert.Throws<DomainValidationException>(() => new Knowledge(Flora(), level));

        Assert.Equal("nivel", error.InvalidData);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(55)]
    [InlineData(100)]
    public void Studying_AcceptsPercentageInRange(int percentage)
    {
        var knowledge = new Knowledge(Flora(), KnowledgeLevel.Studying, percentage);

        Assert.Equal(KnowledgeLevel.Studying, knowledge.Level);
        Assert.Equal(percentage, knowledge.StudyPercentage);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(null)]
    public void Studying_RejectsPercentageOutOfRangeOrMissing(int? percentage)
    {
        var error = Assert.Throws<DomainValidationException>(
            () => new Knowledge(Flora(), KnowledgeLevel.Studying, percentage));

        Assert.Equal("porcentaje de estudio", error.InvalidData);
    }

    [Theory]
    [InlineData(KnowledgeLevel.Unknown)]
    [InlineData(KnowledgeLevel.Sighted)]
    [InlineData(KnowledgeLevel.Studied)]
    public void OtherLevels_RejectPercentage(KnowledgeLevel level)
    {
        var error = Assert.Throws<DomainValidationException>(() => new Knowledge(Flora(), level, 50));

        Assert.Equal("porcentaje de estudio", error.InvalidData);
    }

    [Theory]
    [InlineData(KnowledgeLevel.Unknown)]
    [InlineData(KnowledgeLevel.Sighted)]
    [InlineData(KnowledgeLevel.Studied)]
    public void OtherLevels_AreAcceptedWithoutPercentage(KnowledgeLevel level)
    {
        var knowledge = new Knowledge(Flora(), level);

        Assert.Equal(level, knowledge.Level);
        Assert.Null(knowledge.StudyPercentage);
    }

    [Theory]
    [InlineData(KnowledgeLevel.Studied, 50)]
    [InlineData(KnowledgeLevel.Studying, 101)]
    [InlineData(KnowledgeLevel.Studying, null)]
    [InlineData((KnowledgeLevel)4, null)]
    [InlineData(null, null)]
    public void RejectedChange_KeepsPreviousLevelAndPercentage(KnowledgeLevel? level, int? percentage)
    {
        var knowledge = new Knowledge(Flora(), KnowledgeLevel.Studying, 20);

        Assert.Throws<DomainValidationException>(() => knowledge.ChangeStudy(level, percentage));

        Assert.Equal(KnowledgeLevel.Studying, knowledge.Level);
        Assert.Equal(20, knowledge.StudyPercentage);
    }

    [Fact]
    public void ChangeToStudied_RemovesPercentage()
    {
        var knowledge = new Knowledge(Flora(), KnowledgeLevel.Studying, 20);

        knowledge.ChangeStudy(KnowledgeLevel.Studied);

        Assert.Equal(KnowledgeLevel.Studied, knowledge.Level);
        Assert.Null(knowledge.StudyPercentage);
    }

    [Fact]
    public void RegisterTwoClues_KeepsExactlyThoseTwo()
    {
        var species = Flora();
        var knowledge = new Knowledge(species, KnowledgeLevel.Unknown);
        var first = new Clue("p-1", species);
        var second = new Clue("p-2", species);

        Assert.Empty(knowledge.Clues);

        knowledge.RegisterClue(first);
        knowledge.RegisterClue(second);

        Assert.Equal(new[] { first, second }, knowledge.Clues);
    }

    [Fact]
    public void RegisterClue_KeepsLevelAndPercentage()
    {
        var species = Flora();
        var knowledge = new Knowledge(species, KnowledgeLevel.Studying, 20);

        knowledge.RegisterClue(new Clue("p-1", species));

        Assert.Equal(KnowledgeLevel.Studying, knowledge.Level);
        Assert.Equal(20, knowledge.StudyPercentage);
    }

    [Fact]
    public void RegisterSameClueAgain_HasNoEffect()
    {
        var species = Flora();
        var knowledge = new Knowledge(species, KnowledgeLevel.Sighted);

        knowledge.RegisterClue(new Clue("p-1", species));
        knowledge.RegisterClue(new Clue("p-1", species));

        Assert.Single(knowledge.Clues);
    }

    [Fact]
    public void ClueOfAnotherSpecies_IsRejectedAndRegistryIsKept()
    {
        var species = Flora();
        var knowledge = new Knowledge(species, KnowledgeLevel.Sighted);
        var own = new Clue("p-1", species);
        knowledge.RegisterClue(own);

        var error = Assert.Throws<DomainValidationException>(
            () => knowledge.RegisterClue(new Clue("p-2", Fauna())));

        Assert.Equal("pista", error.InvalidData);
        Assert.Equal(new[] { own }, knowledge.Clues);
    }

    [Fact]
    public void MissingClue_IsRejected()
    {
        var knowledge = new Knowledge(Flora(), KnowledgeLevel.Sighted);

        var error = Assert.Throws<DomainValidationException>(() => knowledge.RegisterClue(null));

        Assert.Equal("pista", error.InvalidData);
        Assert.Empty(knowledge.Clues);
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
