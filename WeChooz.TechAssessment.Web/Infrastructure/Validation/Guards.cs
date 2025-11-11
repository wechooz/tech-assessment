namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal static class Guards
{
    public static bool TryNotNullOrWhiteSpace(string? value, string errorMessage, out string normalized, out string? error)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            normalized = string.Empty;
            error = errorMessage;
            return false;
        }

        normalized = value.Trim();
        error = null;
        return true;
    }

    public static bool TryGreaterThan(int value, int minExclusive, string errorMessage, out string? error)
    {
        if (value <= minExclusive)
        {
            error = errorMessage;
            return false;
        }

        error = null;
        return true;
    }

    public static bool TryNonNegative(int value, string errorMessage, out string? error)
    {
        if (value < 0)
        {
            error = errorMessage;
            return false;
        }

        error = null;
        return true;
    }

    public static bool TryWithinRange(int value, int minInclusive, int maxInclusive, string errorMessage, out string? error)
    {
        if (value < minInclusive || value > maxInclusive)
        {
            error = errorMessage;
            return false;
        }

        error = null;
        return true;
    }
}
