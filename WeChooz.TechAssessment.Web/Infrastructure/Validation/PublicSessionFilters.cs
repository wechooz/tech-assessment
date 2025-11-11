namespace WeChooz.TechAssessment.Web.Infrastructure.Validation;

internal sealed record PublicSessionFilters(
    string? Audience,
    string? Mode,
    DateTime? StartFrom,
    DateTime? StartTo,
    string SortBy,
    string SortDirection);
