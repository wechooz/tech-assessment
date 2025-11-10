using System.Data.Common;
using Dapper;
using WeChooz.TechAssessment.Web.Public.Dto;

namespace WeChooz.TechAssessment.Web.Public;

internal static class PublicSessionsEndpoints
{
    public static IEndpointRouteBuilder MapPublicSessionsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/_api/public/sessions.paged", async (DbConnection conn, string? audience, string? mode, DateTime? startFrom, DateTime? startTo, int? page, int? pageSize, string? sortBy, string? sortDir) =>
            {
                var pageNumber = Math.Max(1, page ?? 1);
                var pageSizeValue = Math.Clamp(pageSize ?? 5, 1, 100);

                string? validatedAudience = null;
                if (!string.IsNullOrWhiteSpace(audience))
                {
                    var candidate = audience.Trim();
                    if (!string.Equals(candidate, "elu", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(candidate, "president", StringComparison.OrdinalIgnoreCase))
                    {
                        return Results.BadRequest(new { message = "Audience invalide. Veuillez choisir « elu » ou « president »." });
                    }

                    validatedAudience = string.Equals(candidate, "elu", StringComparison.OrdinalIgnoreCase) ? "elu" : "president";
                }

                string? validatedMode = null;
                if (!string.IsNullOrWhiteSpace(mode))
                {
                    var candidate = mode.Trim();
                    if (!string.Equals(candidate, "presentiel", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(candidate, "distance", StringComparison.OrdinalIgnoreCase))
                    {
                        return Results.BadRequest(new { message = "Modalité invalide. Veuillez choisir « presentiel » ou « distance »." });
                    }

                    validatedMode = string.Equals(candidate, "presentiel", StringComparison.OrdinalIgnoreCase) ? "presentiel" : "distance";
                }

                var normalizedSortBy = string.IsNullOrWhiteSpace(sortBy) ? "startdate" : sortBy.Trim().ToLowerInvariant();
                if (normalizedSortBy != "startdate" && normalizedSortBy != "title")
                {
                    return Results.BadRequest(new { message = "Tri invalide. Merci de sélectionner « startDate » ou « title »." });
                }

                var normalizedSortDir = string.IsNullOrWhiteSpace(sortDir) ? "asc" : sortDir.Trim().ToLowerInvariant();
                if (normalizedSortDir != "asc" && normalizedSortDir != "desc")
                {
                    return Results.BadRequest(new { message = "Direction de tri invalide. Merci de sélectionner « asc » ou « desc »." });
                }

                var orderColumn = normalizedSortBy == "title" ? "c.Title" : "s.StartDate";
                var orderDir = normalizedSortDir == "desc" ? "DESC" : "ASC";
                var offset = (pageNumber - 1) * pageSizeValue;

                const string baseSql = @"
WITH S AS (
    SELECT s.Id, c.Title, c.ShortDescription, c.Audience, s.StartDate, s.DurationHours, s.DeliveryMode,
           (s.SeatsTotal - s.SeatsTaken) AS SeatsLeft,
           CASE WHEN t.Id IS NULL THEN NULL ELSE (t.FirstName + ' ' + t.LastName) END AS TrainerName
    FROM dbo.[Session] s
    JOIN dbo.[Course]  c ON c.Id = s.CourseId
    LEFT JOIN dbo.[Trainer] t ON t.Id = s.TrainerId
    WHERE (@audience IS NULL OR c.Audience = @audience)
      AND (@mode     IS NULL OR s.DeliveryMode = @mode)
      AND (@startFrom IS NULL OR s.StartDate >= @startFrom)
      AND (@startTo   IS NULL OR s.StartDate <= @startTo)
)
SELECT COUNT(*) OVER() AS Total,
       Id, Title, ShortDescription, Audience, StartDate, DurationHours, DeliveryMode, SeatsLeft, TrainerName
FROM S";

                var sql = $@"{baseSql}
ORDER BY {orderColumn} {orderDir}
OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY;";

                await conn.OpenAsync();
                var rows = (await conn.QueryAsync<SessionPagedRow>(sql, new
                {
                    audience = validatedAudience,
                    mode = validatedMode,
                    startFrom,
                    startTo,
                    offset,
                    take = pageSizeValue
                })).ToList();

                var total = rows.FirstOrDefault()?.Total ?? 0;
                var items = rows
                    .Select(row => new SessionListItemDto(
                        row.Id,
                        row.Title,
                        row.ShortDescription,
                        row.Audience,
                        row.StartDate,
                        row.DurationHours,
                        row.DeliveryMode,
                        row.SeatsLeft,
                        row.TrainerName))
                    .ToList();

                var result = new PagedResult<SessionListItemDto>(items, total, pageNumber, pageSizeValue);
                return Results.Ok(result);
            })
            .WithName("Public_ListSessionsPaged")
            .WithOpenApi();

        endpoints.MapGet("/_api/public/sessions", async (DbConnection conn, string? audience, string? mode, DateTime? startFrom, DateTime? startTo) =>
            {
                const string sql = @"
SELECT
    s.Id,
    c.Title,
    c.ShortDescription,
    c.Audience,
    s.StartDate,
    s.DurationHours,
    s.DeliveryMode,
    (s.SeatsTotal - s.SeatsTaken) AS SeatsLeft,
    CASE WHEN t.Id IS NULL THEN NULL ELSE (t.FirstName + ' ' + t.LastName) END AS TrainerName
FROM dbo.[Session] s
JOIN dbo.[Course]  c ON c.Id = s.CourseId
LEFT JOIN dbo.[Trainer] t ON t.Id = s.TrainerId
WHERE (@audience IS NULL OR c.Audience = @audience)
  AND (@mode     IS NULL OR s.DeliveryMode = @mode)
  AND (@startFrom IS NULL OR s.StartDate >= @startFrom)
  AND (@startTo   IS NULL OR s.StartDate <= @startTo)
ORDER BY s.StartDate ASC;";

                await conn.OpenAsync();
                var rows = await conn.QueryAsync<SessionListItemDto>(sql, new
                {
                    audience,
                    mode,
                    startFrom,
                    startTo
                });
                return Results.Ok(rows);
            })
            .WithName("Public_ListSessions")
            .WithOpenApi();

        endpoints.MapGet("/_api/public/sessions/{id:int}", async (DbConnection conn, int id) =>
            {
                const string sql = @"
SELECT
    s.Id,
    c.Id AS CourseId,
    c.Title,
    c.ShortDescription,
    c.LongDescriptionHtml,
    c.Audience,
    s.StartDate,
    s.DurationHours,
    s.DeliveryMode,
    s.SeatsTotal,
    s.SeatsTaken,
    (s.SeatsTotal - s.SeatsTaken) AS SeatsLeft,
    t.Id AS TrainerId,
    t.FirstName AS TrainerFirstName,
    t.LastName  AS TrainerLastName,
    t.Email     AS TrainerEmail
FROM dbo.[Session] s
JOIN dbo.[Course]  c ON c.Id = s.CourseId
LEFT JOIN dbo.[Trainer] t ON t.Id = s.TrainerId
WHERE s.Id = @id;";

                await conn.OpenAsync();
                var item = await conn.QuerySingleOrDefaultAsync<SessionDetailDto>(sql, new { id });
                return item is null ? Results.NotFound() : Results.Ok(item);
            })
            .WithName("Public_GetSessionDetail")
            .WithOpenApi();

        return endpoints;
    }
}

file sealed record SessionPagedRow(
    int Total,
    int Id,
    string Title,
    string? ShortDescription,
    string Audience,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsLeft,
    string? TrainerName);
