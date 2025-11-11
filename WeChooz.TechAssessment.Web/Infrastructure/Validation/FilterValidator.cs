using System.Collections.Generic;
using System;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal static class FilterValidator
{
    private static readonly string[] AllowedAudiences = ["elu", "president"];
    private static readonly string[] AllowedModes = ["presentiel", "distance"];

    public static bool TryNormalizeAudience(string? value, out string? normalized, out string? error, bool required = false)
    {
        if (!TryNormalizeOptional(value, AllowedAudiences, "Audience invalide. Veuillez choisir « elu » ou « president ».", out normalized, out error, required))
        {
            return false;
        }

        return true;
    }

    public static bool TryNormalizeMode(string? value, out string? normalized, out string? error, bool required = false)
    {
        if (!TryNormalizeOptional(value, AllowedModes, "Modalité invalide. Veuillez choisir « presentiel » ou « distance ».", out normalized, out error, required))
        {
            return false;
        }

        return true;
    }

    public static bool TryValidateDateRange(DateTime? startFrom, DateTime? startTo, out string? error)
    {
        if (startFrom.HasValue && startTo.HasValue && startFrom > startTo)
        {
            error = "Plage de dates invalide. « startFrom » doit être antérieure ou égale à « startTo ».";
            return false;
        }

        error = null;
        return true;
    }

    public static bool TryBuildPublicSessionFilters(
        string? audience,
        string? mode,
        DateTime? startFrom,
        DateTime? startTo,
        string sortBy,
        string sortDirection,
        out PublicSessionFilters filters,
        out string? error)
    {
        filters = default!;

        if (!TryNormalizeAudience(audience, out var normalizedAudience, out error))
        {
            return false;
        }

        if (!TryNormalizeMode(mode, out var normalizedMode, out error))
        {
            return false;
        }

        if (!TryValidateDateRange(startFrom, startTo, out error))
        {
            return false;
        }

        filters = new PublicSessionFilters(
            normalizedAudience,
            normalizedMode,
            startFrom,
            startTo,
            sortBy,
            sortDirection);

        return true;
    }

    private static bool TryNormalizeOptional(string? value, IReadOnlyCollection<string> allowed, string errorMessage, out string? normalized, out string? error, bool required)
    {
        normalized = null;

        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                error = errorMessage;
                return false;
            }

            error = null;
            return true;
        }

        var candidate = value.Trim().ToLowerInvariant();
        if (!allowed.Contains(candidate, StringComparer.Ordinal))
        {
            error = errorMessage;
            return false;
        }

        normalized = candidate;
        error = null;
        return true;
    }
}
