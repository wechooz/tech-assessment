using System;
using WeChooz.TechAssessment.Web.Public;

namespace WeChooz.TechAssessment.Tests.Public;

public class PublicSessionFilterValidatorTests
{
    [Fact]
    public void TryNormalize_ReturnsCanonicalValues_ForValidInputs()
    {
        // Arrange
        var startFrom = new DateTime(2025, 01, 01);
        var startTo = new DateTime(2025, 02, 01);

        // Act
        var ok = PublicSessionFilterValidator.TryNormalize(
            "  ELU ",
            " Distance",
            startFrom,
            startTo,
            null,
            "DESC",
            out var filters,
            out var error);

        // Assert
        Assert.True(ok);
        Assert.Null(error);
        Assert.NotNull(filters);
        Assert.Equal("elu", filters!.Audience);
        Assert.Equal("distance", filters.Mode);
        Assert.Equal(startFrom, filters.StartFrom);
        Assert.Equal(startTo, filters.StartTo);
        Assert.Equal("startdate", filters.SortBy);
        Assert.Equal("desc", filters.SortDirection);
    }

    [Fact]
    public void TryNormalize_ReturnsError_ForUnknownAudience()
    {
        var ok = PublicSessionFilterValidator.TryNormalize(
            "marketing",
            "presentiel",
            null,
            null,
            null,
            null,
            out _,
            out var error);

        Assert.False(ok);
        Assert.Equal("Audience invalide. Veuillez choisir « elu » ou « president ».", error);
    }

    [Fact]
    public void TryNormalize_ReturnsError_WhenStartFromIsAfterStartTo()
    {
        var ok = PublicSessionFilterValidator.TryNormalize(
            "elu",
            "presentiel",
            new DateTime(2025, 05, 10),
            new DateTime(2025, 05, 01),
            null,
            null,
            out _,
            out var error);

        Assert.False(ok);
        Assert.Equal("Plage de dates invalide. « startFrom » doit être antérieure ou égale à « startTo ».", error);
    }
}
