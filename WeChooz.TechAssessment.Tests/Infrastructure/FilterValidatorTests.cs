using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Tests.Infrastructure;

public class FilterValidatorTests
{
    [Fact]
    public void TryNormalizeAudience_ReturnsCanonicalValue()
    {
        var ok = FilterValidator.TryNormalizeAudience("  ELU ", out var normalized, out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal("elu", normalized);
    }

    [Fact]
    public void TryNormalizeAudience_ReturnsError_WhenUnknown()
    {
        var ok = FilterValidator.TryNormalizeAudience("marketing", out _, out var error);

        Assert.False(ok);
        Assert.Equal("Audience invalide. Veuillez choisir « elu » ou « president ».", error);
    }

    [Fact]
    public void TryBuildPublicSessionFilters_ReturnsNormalizedFilters()
    {
        var ok = FilterValidator.TryBuildPublicSessionFilters(
            "PRÉSIDENT",
            " Distance ",
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(2),
            Sorting.Public.DefaultColumn,
            Sorting.Directions.Descending,
            out var filters,
            out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal("president", filters!.Audience);
        Assert.Equal("distance", filters.Mode);
        Assert.Equal(Sorting.Public.DefaultColumn, filters.SortBy);
        Assert.Equal(Sorting.Directions.Descending, filters.SortDirection);
    }

    [Fact]
    public void TryBuildPublicSessionFilters_ReturnsError_WhenDatesInverted()
    {
        var ok = FilterValidator.TryBuildPublicSessionFilters(
            "elu",
            "presentiel",
            DateTime.UtcNow.AddDays(2),
            DateTime.UtcNow.AddDays(1),
            Sorting.Public.DefaultColumn,
            Sorting.Directions.Ascending,
            out _,
            out var error);

        Assert.False(ok);
        Assert.Equal("Plage de dates invalide. « startFrom » doit être antérieure ou égale à « startTo ».", error);
    }
}
