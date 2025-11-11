using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Errors;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;
using WeChooz.TechAssessment.Web.Public.Dto;

namespace WeChooz.TechAssessment.Web.Public;

internal static class PublicSessionsEndpoints
{
    public static IEndpointRouteBuilder MapPublicSessionsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet($"{RoutePrefixes.Public}/sessions.paged", async (
                ISessionRepository sessionRepository,
                string? audience,
                string? mode,
                DateTime? startFrom,
                DateTime? startTo,
                int? page,
                int? pageSize,
                string? sortBy,
                string? sortDir,
                CancellationToken ct) =>
            {
                if (!PagingValidator.TryNormalize(page, pageSize, out var pageNumber, out var pageSizeValue, out var pagingError))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(pagingError!));
                }

                if (!SortingValidator.TryNormalizeColumn(sortBy, Sorting.Public.DefaultColumn, Sorting.Public.AllowedColumns, out var normalizedSortBy, out var sortColumnError))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(sortColumnError!));
                }

                if (!SortingValidator.TryNormalizeDirection(sortDir, out var normalizedSortDir, out var sortDirectionError))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(sortDirectionError!));
                }

                if (!FilterValidator.TryBuildPublicSessionFilters(
                        audience,
                        mode,
                        startFrom,
                        startTo,
                        normalizedSortBy,
                        normalizedSortDir,
                        out var filters,
                        out var filterError))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(filterError!));
                }

                var result = await sessionRepository.SearchPublicSessionsAsync(
                    filters,
                    pageNumber,
                    pageSizeValue,
                    filters.SortBy,
                    filters.SortDirection,
                    ct);

                return Results.Ok(result);
            })
            .WithName("Public_ListSessionsPaged")
            .WithOpenApi();

        endpoints.MapGet($"{RoutePrefixes.Public}/sessions", async (
                ISessionRepository sessionRepository,
                string? audience,
                string? mode,
                DateTime? startFrom,
                DateTime? startTo,
                CancellationToken ct) =>
            {
                if (!FilterValidator.TryNormalizeAudience(audience, out var normalizedAudience, out var error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryNormalizeMode(mode, out var normalizedMode, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryValidateDateRange(startFrom, startTo, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                var rows = await sessionRepository.ListPublicSessionsAsync(normalizedAudience, normalizedMode, startFrom, startTo, ct);
                return Results.Ok(rows);
            })
            .WithName("Public_ListSessions")
            .WithOpenApi();

        endpoints.MapGet($"{RoutePrefixes.Public}/sessions/{{id:int}}", async (ISessionRepository sessionRepository, int id, CancellationToken ct) =>
            {
                var item = await sessionRepository.GetPublicSessionDetailAsync(id, ct);
                return item is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Session introuvable."))
                    : Results.Ok(item);
            })
            .WithName("Public_GetSessionDetail")
            .WithOpenApi();

        return endpoints;
    }
}
