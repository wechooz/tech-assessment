using System.Text.RegularExpressions;

namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal static partial class EmailValidator
{
    private static readonly Regex EmailRegex = EmailRegexFactory();

    public static bool TryNormalize(string? value, out string normalized, out string? error)
    {
        normalized = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
        {
            error = "Veuillez fournir une adresse e-mail.";
            return false;
        }

        normalized = value.Trim().ToLowerInvariant();
        if (!EmailRegex.IsMatch(normalized))
        {
            error = "Veuillez fournir une adresse e-mail valide.";
            normalized = string.Empty;
            return false;
        }

        error = null;
        return true;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 200)]
    private static partial Regex EmailRegexFactory();
}
