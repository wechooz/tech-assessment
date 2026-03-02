using Dapper;
using Markdig;
using WeChooz.TechAssessment.Web.Data;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class PublicEndpoints
{
    public static void MapPublicEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/public");

        group.MapGet("/sessions", async (
            IConfiguration config,
            int? population,
            int? mode,
            DateTime? from,
            DateTime? to,
            DateTime? before,
            DateTime? after
        ) =>
        {
            using var db = Db.Open(config);

            var where = new List<string> { "s.IsCancelled = 0" };
            var p = new DynamicParameters();

            if (population is not null)
            {
                where.Add("c.TargetPopulation = @population");
                p.Add("population", population);
            }

            if (mode is not null)
            {
                where.Add("s.DeliveryMode = @mode");
                p.Add("mode", mode);
            }

            if (from is not null && to is not null)
            {
                where.Add("s.StartAt >= @from AND s.StartAt <= @to");
                p.Add("from", from);
                p.Add("to", to);
            }
            else
            {
                if (before is not null)
                {
                    where.Add("s.StartAt <= @before");
                    p.Add("before", before);
                }

                if (after is not null)
                {
                    where.Add("s.StartAt >= @after");
                    p.Add("after", after);
                }
            }

            var sql = $@"
SELECT
    s.Id               AS SessionId,
    s.StartAt          AS StartAt,
    s.DeliveryMode     AS DeliveryMode,
    (c.MaxCapacity - ISNULL(sp.CountParticipants, 0)) AS RemainingSeats,

    c.Id               AS CourseId,
    c.Name             AS CourseName,
    c.Chapo            AS Chapo,
    c.TargetPopulation AS TargetPopulation,
    c.DurationDays     AS DurationDays,
    c.MaxCapacity      AS MaxCapacity,
    c.TrainerFirstName AS TrainerFirstName,
    c.TrainerLastName  AS TrainerLastName
FROM dbo.Sessions s
JOIN dbo.Courses c ON c.Id = s.CourseId
LEFT JOIN (
    SELECT SessionId, COUNT(*) AS CountParticipants
    FROM dbo.SessionParticipants
    GROUP BY SessionId
) sp ON sp.SessionId = s.Id
WHERE {string.Join(" AND ", where)}
ORDER BY s.StartAt ASC;";

            var rows = await db.QueryAsync<PublicSessionListItemDto>(sql, p);
            return Results.Ok(rows);
        });

        // GET /api/public/sessions/{id}
        group.MapGet("/sessions/{id:int}", async (IConfiguration config, int id) =>
        {
            using var db = Db.Open(config);

            var sql = @"
SELECT TOP(1)
    s.Id               AS SessionId,
    s.StartAt          AS StartAt,
    s.DeliveryMode     AS DeliveryMode,
    (c.MaxCapacity - ISNULL(sp.CountParticipants, 0)) AS RemainingSeats,

    c.Id               AS CourseId,
    c.Name             AS CourseName,
    c.Chapo            AS Chapo,
    c.TargetPopulation AS TargetPopulation,
    c.DurationDays     AS DurationDays,
    c.MaxCapacity      AS MaxCapacity,
    c.TrainerFirstName AS TrainerFirstName,
    c.TrainerLastName  AS TrainerLastName,
    c.DescriptionMarkdown AS DescriptionMarkdown
FROM dbo.Sessions s
JOIN dbo.Courses c ON c.Id = s.CourseId
LEFT JOIN (
    SELECT SessionId, COUNT(*) AS CountParticipants
    FROM dbo.SessionParticipants
    GROUP BY SessionId
) sp ON sp.SessionId = s.Id
WHERE s.Id = @id AND s.IsCancelled = 0;";

            var row = await db.QuerySingleOrDefaultAsync(sql, new { id });
            if (row is null) return Results.NotFound();

            string md = row.DescriptionMarkdown ?? "";
            string html = Markdown.ToHtml(md);

            var dto = new PublicSessionDetailDto(
                SessionId: row.SessionId,
                StartAt: row.StartAt,
                DeliveryMode: row.DeliveryMode,
                RemainingSeats: row.RemainingSeats,
                CourseId: row.CourseId,
                CourseName: row.CourseName,
                Chapo: row.Chapo,
                TargetPopulation: row.TargetPopulation,
                DurationDays: row.DurationDays,
                MaxCapacity: row.MaxCapacity,
                TrainerFirstName: row.TrainerFirstName,
                TrainerLastName: row.TrainerLastName,
                DescriptionHtml: html
            );

            return Results.Ok(dto);
        });
    }
}