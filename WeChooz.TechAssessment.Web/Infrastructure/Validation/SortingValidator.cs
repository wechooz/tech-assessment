using System;
using System.Collections.Generic;
using System.Linq;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal static class SortingValidator
{
    public static bool TryNormalizeColumn(string? requestedColumn, string defaultColumn, IReadOnlyCollection<string> allowedColumns, out string normalized, out string? error)
    {
        var candidate = string.IsNullOrWhiteSpace(requestedColumn)
            ? defaultColumn
            : requestedColumn.Trim().ToLowerInvariant();

        if (!allowedColumns.Contains(candidate, StringComparer.Ordinal))
        {
            normalized = defaultColumn;
            error = $"Tri invalide. Merci de sélectionner {string.Join(" ou ", allowedColumns)}.";
            return false;
        }

        normalized = candidate;
        error = null;
        return true;
    }

    public static bool TryNormalizeDirection(string? requestedDirection, out string normalized, out string? error)
    {
        var candidate = string.IsNullOrWhiteSpace(requestedDirection)
            ? Sorting.Directions.Default
            : requestedDirection.Trim().ToLowerInvariant();

        if (!Sorting.Directions.Allowed.Contains(candidate, StringComparer.Ordinal))
        {
            normalized = Sorting.Directions.Default;
            error = "Direction de tri invalide. Merci de sélectionner « asc » ou « desc ».";
            return false;
        }

        normalized = candidate;
        error = null;
        return true;
    }
}
