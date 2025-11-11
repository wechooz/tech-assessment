using System;
using System.Globalization;
using System.Linq;

namespace WeChooz.TechAssessment.Web.Public;

internal static class PublicSessionFilterValidator
{
    private static readonly string[] AllowedAudiences = ["elu", "president"];
    private static readonly string[] AllowedModes = ["presentiel", "distance"];

    public static bool TryNormalize(
        string? audience,
        string? mode,
        DateTime? startFrom,
        DateTime? startTo,
        string? sortBy,
        string? sortDir,
        out PublicSessionFilters filters,
        out string? errorMessage)
    {
        filters = default!;
        errorMessage = null;

        var normalizedAudience = NormalizeOptionalValue(audience);
        if (normalizedAudience is not null && !AllowedAudiences.Contains(normalizedAudience, StringComparer.Ordinal))
        {
            errorMessage = "Audience invalide. Veuillez choisir « elu » ou « president ».";
            return false;
        }

        var normalizedMode = NormalizeOptionalValue(mode);
        if (normalizedMode is not null && !AllowedModes.Contains(normalizedMode, StringComparer.Ordinal))
        {
            errorMessage = "Modalité invalide. Veuillez choisir « presentiel » ou « distance ».";
            return false;
        }

        if (startFrom.HasValue && startTo.HasValue && startFrom > startTo)
        {
            errorMessage = "Plage de dates invalide. « startFrom » doit être antérieure ou égale à « startTo ».";
            return false;
        }

        var normalizedSortBy = string.IsNullOrWhiteSpace(sortBy)
            ? "startdate"
            : sortBy.Trim().ToLower(CultureInfo.InvariantCulture);
        if (normalizedSortBy is not ("startdate" or "title"))
        {
            errorMessage = "Tri invalide. Merci de sélectionner « startDate » ou « title ».";
            return false;
        }

        var normalizedSortDir = string.IsNullOrWhiteSpace(sortDir)
            ? "asc"
            : sortDir.Trim().ToLower(CultureInfo.InvariantCulture);
        if (normalizedSortDir is not ("asc" or "desc"))
        {
            errorMessage = "Direction de tri invalide. Merci de sélectionner « asc » ou « desc ».";
            return false;
        }

        filters = new PublicSessionFilters(
            normalizedAudience,
            normalizedMode,
            startFrom,
            startTo,
            normalizedSortBy,
            normalizedSortDir);

        return true;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length == 0 ? null : trimmed.ToLowerInvariant();
    }
}

internal sealed record PublicSessionFilters(
    string? Audience,
    string? Mode,
    DateTime? StartFrom,
    DateTime? StartTo,
    string SortBy,
    string SortDirection);
