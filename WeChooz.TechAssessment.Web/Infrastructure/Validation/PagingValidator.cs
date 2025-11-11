using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal static class PagingValidator
{
    public static bool TryNormalize(int? page, int? pageSize, out int normalizedPage, out int normalizedPageSize, out string? error)
    {
        normalizedPage = page ?? Paging.DefaultPage;
        normalizedPageSize = pageSize ?? Paging.DefaultPageSize;

        if (normalizedPage < Paging.DefaultPage)
        {
            error = "Le numéro de page doit être supérieur ou égal à 1.";
            return false;
        }

        if (normalizedPageSize < Paging.MinPageSize || normalizedPageSize > Paging.MaxPageSize)
        {
            error = $"La taille de page doit être comprise entre {Paging.MinPageSize} et {Paging.MaxPageSize}.";
            return false;
        }

        error = null;
        return true;
    }
}
