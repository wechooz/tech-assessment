using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Tests.Infrastructure;

public class EmailValidatorTests
{
    [Fact]
    public void TryNormalize_ReturnsLowerInvariantEmail()
    {
        var ok = EmailValidator.TryNormalize("  User@Example.com  ", out var email, out var error);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal("user@example.com", email);
    }

    [Fact]
    public void TryNormalize_ReturnsError_WhenMissingAt()
    {
        var ok = EmailValidator.TryNormalize("foo.example.com", out _, out var error);

        Assert.False(ok);
        Assert.Equal("Veuillez fournir une adresse e-mail valide.", error);
    }

    [Fact]
    public void TryNormalize_ReturnsError_WhenEmpty()
    {
        var ok = EmailValidator.TryNormalize("   ", out _, out var error);

        Assert.False(ok);
        Assert.Equal("Veuillez fournir une adresse e-mail.", error);
    }
}
