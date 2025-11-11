using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Tests.Infrastructure;

public class PagingValidatorTests
{
    [Fact]
    public void TryNormalize_UsesDefaults_WhenValuesAreNull()
    {
        var ok = PagingValidator.TryNormalize(null, null, out var page, out var pageSize, out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal(1, page);
        Assert.Equal(5, pageSize);
    }

    [Fact]
    public void TryNormalize_ReturnsError_WhenPageLessThanOne()
    {
        var ok = PagingValidator.TryNormalize(0, 10, out _, out _, out var error);

        Assert.False(ok);
        Assert.Equal("Le numéro de page doit être supérieur ou égal à 1.", error);
    }

    [Fact]
    public void TryNormalize_ReturnsError_WhenPageSizeOutOfRange()
    {
        var ok = PagingValidator.TryNormalize(1, 500, out _, out _, out var error);

        Assert.False(ok);
        Assert.Equal("La taille de page doit être comprise entre 1 et 100.", error);
    }
}
