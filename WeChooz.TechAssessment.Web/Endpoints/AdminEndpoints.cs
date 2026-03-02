using Dapper;
using Microsoft.AspNetCore.Authorization;
using WeChooz.TechAssessment.Web.Data;


namespace WeChooz.TechAssessment.Web.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin")
            .RequireAuthorization(); 
        
        // --------------------------
        // COURSES (formation only)
        // --------------------------
        var courses = group.MapGroup("/courses").RequireAuthorization("Formation");

        courses.MapGet("", async (IConfiguration config) =>
        {
            using var db = Db.Open(config);
            var rows = await db.QueryAsync("""
                SELECT 
                    Id                 AS id,
                    Name               AS name,
                    Chapo              AS chapo,
                    DescriptionMarkdown AS descriptionMarkdown,
                    DurationDays       AS durationDays,
                    TargetPopulation   AS targetPopulation,
                    MaxCapacity        AS maxCapacity,
                    TrainerFirstName   AS trainerFirstName,
                    TrainerLastName    AS trainerLastName
                FROM dbo.Courses
                ORDER BY Id DESC
            """);
            return Results.Ok(rows);
        });

        courses.MapGet("/{id:int}", async (IConfiguration config, int id) =>
        {
            using var db = Db.Open(config);
            var row = await db.QuerySingleOrDefaultAsync("""
                SELECT 
                    Id                 AS id,
                    Name               AS name,
                    Chapo              AS chapo,
                    DescriptionMarkdown AS descriptionMarkdown,
                    DurationDays       AS durationDays,
                    TargetPopulation   AS targetPopulation,
                    MaxCapacity        AS maxCapacity,
                    TrainerFirstName   AS trainerFirstName,
                    TrainerLastName    AS trainerLastName
                FROM dbo.Courses
                WHERE Id = @id
            """, new { id });

            return row is null ? Results.NotFound() : Results.Ok(row);
        });

        courses.MapPost("", async (IConfiguration config, CourseCreateRequest req) =>
        {
            using var db = Db.Open(config);

            var id = await db.ExecuteScalarAsync<int>("""
                INSERT INTO dbo.Courses (Name, Chapo, DescriptionMarkdown, DurationDays, TargetPopulation, MaxCapacity, TrainerFirstName, TrainerLastName)
                OUTPUT INSERTED.Id
                VALUES (@Name, @Chapo, @DescriptionMarkdown, @DurationDays, @TargetPopulation, @MaxCapacity, @TrainerFirstName, @TrainerLastName)
            """, req);

            return Results.Created($"/api/admin/courses/{id}", new { id });
        });

        courses.MapPut("/{id:int}", async (IConfiguration config, int id, CourseUpdateRequest req) =>
        {
            using var db = Db.Open(config);

            var affected = await db.ExecuteAsync("""
                UPDATE dbo.Courses
                SET Name=@Name,
                    Chapo=@Chapo,
                    DescriptionMarkdown=@DescriptionMarkdown,
                    DurationDays=@DurationDays,
                    TargetPopulation=@TargetPopulation,
                    MaxCapacity=@MaxCapacity,
                    TrainerFirstName=@TrainerFirstName,
                    TrainerLastName=@TrainerLastName
                WHERE Id=@Id
            """, new
            {
                Id = id,
                req.Name,
                req.Chapo,
                req.DescriptionMarkdown,
                req.DurationDays,
                req.TargetPopulation,
                req.MaxCapacity,
                req.TrainerFirstName,
                req.TrainerLastName
            });

            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });

        courses.MapDelete("/{id:int}", async (IConfiguration config, int id) =>
        {
            using var db = Db.Open(config);
            var affected = await db.ExecuteAsync("DELETE FROM dbo.Courses WHERE Id=@id", new { id });
            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });

        // --------------------------
        // SESSIONS (formation only)
        // --------------------------
        var sessions = group.MapGroup("/sessions").RequireAuthorization("Formation");

        sessions.MapGet("", async (IConfiguration config) =>
        {
            using var db = Db.Open(config);
            var rows = await db.QueryAsync("""
                SELECT 
                    s.Id          AS id,
                    s.CourseId    AS courseId,
                    s.StartAt     AS startAt,
                    s.DeliveryMode AS deliveryMode,
                    s.IsCancelled AS isCancelled,
                    s.CreatedAt   AS createdAt,
                    c.Name        AS courseName
                FROM dbo.Sessions s
                JOIN dbo.Courses c ON c.Id = s.CourseId
                ORDER BY s.StartAt DESC
            """);
            return Results.Ok(rows);
        });

        sessions.MapGet("/{id:int}", async (IConfiguration config, int id) =>
        {
            using var db = Db.Open(config);
            var row = await db.QuerySingleOrDefaultAsync("""
                SELECT 
                    s.Id          AS id,
                    s.CourseId    AS courseId,
                    s.StartAt     AS startAt,
                    s.DeliveryMode AS deliveryMode,
                    s.IsCancelled AS isCancelled,
                    s.CreatedAt   AS createdAt,
                    c.Name        AS courseName
                FROM dbo.Sessions s
                JOIN dbo.Courses c ON c.Id = s.CourseId
                WHERE s.Id = @id
            """, new { id });

            return row is null ? Results.NotFound() : Results.Ok(row);
        });

        sessions.MapPost("", async (IConfiguration config, SessionCreateRequest req) =>
        {
            using var db = Db.Open(config);

            // ensure course exists
            var exists = await db.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Courses WHERE Id=@CourseId", req);
            if (exists == 0) return Results.BadRequest(new { error = "CourseId not found." });

            var id = await db.ExecuteScalarAsync<int>("""
                INSERT INTO dbo.Sessions (CourseId, StartAt, DeliveryMode, IsCancelled)
                OUTPUT INSERTED.Id
                VALUES (@CourseId, @StartAt, @DeliveryMode, 0)
            """, req);

            return Results.Created($"/api/admin/sessions/{id}", new { id });
        });

        sessions.MapPut("/{id:int}", async (IConfiguration config, int id, SessionUpdateRequest req) =>
        {
            using var db = Db.Open(config);

            var affected = await db.ExecuteAsync("""
                UPDATE dbo.Sessions
                SET CourseId=@CourseId,
                    StartAt=@StartAt,
                    DeliveryMode=@DeliveryMode
                WHERE Id=@Id
            """, new { Id = id, req.CourseId, req.StartAt, req.DeliveryMode });

            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });

        sessions.MapPost("/{id:int}/cancel", async (IConfiguration config, int id) =>
        {
            using var db = Db.Open(config);
            var affected = await db.ExecuteAsync("""
                UPDATE dbo.Sessions SET IsCancelled = 1
                WHERE Id=@id
            """, new { id });

            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });

        // --------------------------
        // PARTICIPANTS (formation OR sales)
        // --------------------------
        var participants = group.MapGroup("/sessions/{sessionId:int}/participants")
            .RequireAuthorization(policy => policy.RequireRole("formation", "sales"));

        participants.MapGet("", async (IConfiguration config, int sessionId) =>
        {
            using var db = Db.Open(config);

            var rows = await db.QueryAsync("""
                SELECT 
                    p.Id        AS id,
                    p.FirstName AS firstName,
                    p.LastName  AS lastName,
                    p.Email     AS email,
                    p.Company   AS company
                FROM dbo.SessionParticipants sp
                JOIN dbo.Participants p ON p.Id = sp.ParticipantId
                WHERE sp.SessionId = @sessionId
                ORDER BY p.LastName, p.FirstName
            """, new { sessionId });

            return Results.Ok(rows);
        });

        participants.MapPost("", async (IConfiguration config, int sessionId, ParticipantCreateRequest req) =>
        {
            using var db = Db.Open(config);

            // session exists?
            var sessionExists = await db.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Sessions WHERE Id=@sessionId", new { sessionId });
            if (sessionExists == 0) return Results.NotFound(new { error = "Session not found." });

            // create or reuse participant by email
            var participantId = await db.ExecuteScalarAsync<int?>("""
                SELECT Id FROM dbo.Participants WHERE Email = @Email
            """, req);

            int pid;
            if (participantId is null)
            {
                pid = await db.ExecuteScalarAsync<int>("""
                    INSERT INTO dbo.Participants (FirstName, LastName, Email, Company)
                    OUTPUT INSERTED.Id
                    VALUES (@FirstName, @LastName, @Email, @Company)
                """, req);
            }
            else
            {
                pid = participantId.Value;
            }

            // avoid duplicates
            var linkExists = await db.ExecuteScalarAsync<int>("""
                SELECT COUNT(1) FROM dbo.SessionParticipants
                WHERE SessionId=@sessionId AND ParticipantId=@pid
            """, new { sessionId, pid });

            if (linkExists > 0) return Results.Conflict(new { error = "Participant already in this session." });

            // capacity check
            var maxCapacity = await db.ExecuteScalarAsync<int>("""
                SELECT c.MaxCapacity
                FROM dbo.Sessions s
                JOIN dbo.Courses c ON c.Id = s.CourseId
                WHERE s.Id = @sessionId
            """, new { sessionId });

            var currentCount = await db.ExecuteScalarAsync<int>("""
                SELECT COUNT(*) FROM dbo.SessionParticipants WHERE SessionId=@sessionId
            """, new { sessionId });

            if (currentCount >= maxCapacity)
                return Results.BadRequest(new { error = "Session is full." });

            await db.ExecuteAsync("""
                INSERT INTO dbo.SessionParticipants (SessionId, ParticipantId)
                VALUES (@sessionId, @pid)
            """, new { sessionId, pid });

            return Results.Created($"/api/admin/sessions/{sessionId}/participants", new { participantId = pid });
        });

        participants.MapDelete("/{participantId:int}", async (IConfiguration config, int sessionId, int participantId) =>
        {
            using var db = Db.Open(config);

            var affected = await db.ExecuteAsync("""
                DELETE FROM dbo.SessionParticipants
                WHERE SessionId=@sessionId AND ParticipantId=@participantId
            """, new { sessionId, participantId });

            return affected == 0 ? Results.NotFound() : Results.NoContent();
        });
    }

    // Requests 
    public sealed record CourseCreateRequest(
        string Name,
        string Chapo,
        string DescriptionMarkdown,
        int DurationDays,
        int TargetPopulation,
        int MaxCapacity,
        string TrainerFirstName,
        string TrainerLastName
    );

    public sealed record CourseUpdateRequest(
        string Name,
        string Chapo,
        string DescriptionMarkdown,
        int DurationDays,
        int TargetPopulation,
        int MaxCapacity,
        string TrainerFirstName,
        string TrainerLastName
    );

    public sealed record SessionCreateRequest(
        int CourseId,
        DateTime StartAt,
        int DeliveryMode
    );

    public sealed record SessionUpdateRequest(
        int CourseId,
        DateTime StartAt,
        int DeliveryMode
    );

    public sealed record ParticipantCreateRequest(
        string FirstName,
        string LastName,
        string Email,
        string Company
    );
    public sealed record CourseUpsertRequest(
        string Name,
        string Chapo,
        string DescriptionMarkdown,
        int DurationDays,
        int TargetPopulation,
        int MaxCapacity,
        string TrainerFirstName,
        string TrainerLastName
    );

    public sealed record SessionUpsertRequest(
        int CourseId,
        DateTime StartAt,
        int DeliveryMode
    );

}