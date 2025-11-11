using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Tests.Infrastructure;

public class SortingValidatorTests
{
    [Fact]
    public void TryNormalizeColumn_ReturnsDefault_WhenNull()
    {
        var ok = SortingValidator.TryNormalizeColumn(null, Sorting.Public.DefaultColumn, Sorting.Public.AllowedColumns, out var column, out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal(Sorting.Public.DefaultColumn, column);
    }

    [Fact]
    public void TryNormalizeColumn_ReturnsError_WhenUnknown()
    {
        var ok = SortingValidator.TryNormalizeColumn("unknown", Sorting.Public.DefaultColumn, Sorting.Public.AllowedColumns, out _, out var error);

        Assert.False(ok);
        Assert.Equal("Tri invalide. Merci de sélectionner startdate ou title.", error);
    }

    [Fact]
    public void TryNormalizeDirection_UsesDefault_WhenNull()
    {
        var ok = SortingValidator.TryNormalizeDirection(null, out var dir, out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal(Sorting.Directions.Default, dir);
    }

    [Fact]
    public void TryNormalizeDirection_ReturnsError_WhenInvalid()
    {
        var ok = SortingValidator.TryNormalizeDirection("south", out _, out var error);

        Assert.False(ok);
        Assert.Equal("Direction de tri invalide. Merci de sélectionner « asc » ou « desc ».", error);
    }
}
