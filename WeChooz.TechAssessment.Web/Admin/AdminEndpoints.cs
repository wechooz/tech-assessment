using System.Data;
using System.Data.Common;
using System.Security.Claims;
using Dapper;
using WeChooz.TechAssessment.Web.Admin.Dto;

namespace WeChooz.TechAssessment.Web.Admin;

internal static class AdminEndpoints
{
    private const string CourseDetailSql = """
SELECT
    Id,
    Title,
    ShortDescription,
    LongDescriptionMarkdown,
    LongDescriptionHtml,
    Audience,
    DeliveryMode
FROM dbo.[Course]
WHERE Id = @id;
""";

    private const string TrainerDetailSql = """
SELECT
    Id,
    FirstName,
    LastName,
    Email
FROM dbo.[Trainer]
WHERE Id = @id;
""";

    private const string SessionDetailSql = """
SELECT
    Id,
    CourseId,
    TrainerId,
    StartDate,
    DurationHours,
    DeliveryMode,
    SeatsTotal,
    SeatsTaken
FROM dbo.[Session]
WHERE Id = @id;
""";

    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var admin = endpoints.MapGroup("/_api/admin").RequireAuthorization();

        admin.MapGet("/me", (ClaimsPrincipal principal) =>
        {
            var login = principal.Identity?.Name ?? "inconnu";
            var isFormation = principal.IsInRole("formation");
            var isSales = principal.IsInRole("sales");

            return Results.Ok(new AdminProfileDto(
                login,
                isFormation,
                isFormation,
                isFormation,
                isFormation || isSales));
        });

        admin.MapGet("/courses", async (IDbConnection conn, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);

            const string sql = """
SELECT Id, Title, Audience, DeliveryMode
FROM dbo.[Course]
ORDER BY Title;
""";

            var items = await conn.QueryAsync<CourseAdminListItem>(new CommandDefinition(sql, cancellationToken: ct));
            return Results.Ok(items);
        })
        .RequireAuthorization("Formation");

        admin.MapGet("/courses/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);
            var command = new CommandDefinition(CourseDetailSql, new { id }, cancellationToken: ct);
            var course = await conn.QuerySingleOrDefaultAsync<CourseAdminDetail>(command);
            return course is null ? Results.NotFound() : Results.Ok(course);
        })
        .RequireAuthorization("Formation");

        admin.MapPost("/courses", async (IDbConnection conn, CourseCreateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateCourse(dto.Title, dto.Audience, dto.DeliveryMode);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            var (markdown, html) = CourseContentFormatter.Normalize(dto.LongDescriptionMarkdown, dto.LongDescriptionHtml);
            await EnsureConnectionOpenAsync(conn, ct);

            const string insertSql = """
INSERT INTO dbo.[Course] (Title, ShortDescription, LongDescriptionMarkdown, LongDescriptionHtml, Audience, DeliveryMode)
VALUES (@Title, @ShortDescription, @LongDescriptionMarkdown, @LongDescriptionHtml, @Audience, @DeliveryMode);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

            var insertCommand = new CommandDefinition(insertSql, new
            {
                dto.Title,
                dto.ShortDescription,
                LongDescriptionMarkdown = markdown,
                LongDescriptionHtml = html,
                dto.Audience,
                dto.DeliveryMode
            }, cancellationToken: ct);

            var newId = await conn.ExecuteScalarAsync<int>(insertCommand);
            var detailCommand = new CommandDefinition(CourseDetailSql, new { id = newId }, cancellationToken: ct);
            var created = await conn.QuerySingleAsync<CourseAdminDetail>(detailCommand);
            return Results.Created($"/_api/admin/courses/{newId}", created);
        })
        .RequireAuthorization("Formation");

        admin.MapPut("/courses/{id:int}", async (IDbConnection conn, int id, CourseUpdateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateCourse(dto.Title, dto.Audience, dto.DeliveryMode);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            var (markdown, html) = CourseContentFormatter.Normalize(dto.LongDescriptionMarkdown, dto.LongDescriptionHtml);
            await EnsureConnectionOpenAsync(conn, ct);

            const string updateSql = """
UPDATE dbo.[Course]
SET Title = @Title,
    ShortDescription = @ShortDescription,
    LongDescriptionMarkdown = @LongDescriptionMarkdown,
    LongDescriptionHtml = @LongDescriptionHtml,
    Audience = @Audience,
    DeliveryMode = @DeliveryMode
WHERE Id = @Id;
""";

            var updateCommand = new CommandDefinition(updateSql, new
            {
                Id = id,
                dto.Title,
                dto.ShortDescription,
                LongDescriptionMarkdown = markdown,
                LongDescriptionHtml = html,
                dto.Audience,
                dto.DeliveryMode
            }, cancellationToken: ct);

            var affected = await conn.ExecuteAsync(updateCommand);
            if (affected == 0)
                return Results.NotFound();

            var detailCommand = new CommandDefinition(CourseDetailSql, new { id }, cancellationToken: ct);
            var updated = await conn.QuerySingleAsync<CourseAdminDetail>(detailCommand);
            return Results.Ok(updated);
        });

        admin.MapDelete("/courses/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);

            const string sessionCountSql = "SELECT COUNT(1) FROM dbo.[Session] WHERE CourseId = @Id;";
            var sessionCount = await conn.ExecuteScalarAsync<int>(new CommandDefinition(sessionCountSql, new { Id = id }, cancellationToken: ct));
            if (sessionCount > 0)
            {
                return Results.Conflict(new { message = "Impossible de supprimer ce cours car des sessions y sont rattachées." });
            }

            const string deleteSql = "DELETE FROM dbo.[Course] WHERE Id = @Id;";
            var deleted = await conn.ExecuteAsync(new CommandDefinition(deleteSql, new { Id = id }, cancellationToken: ct));
            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });

        admin.MapGet("/trainers", async (IDbConnection conn, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);

            const string sql = """
SELECT Id, FirstName, LastName, Email
FROM dbo.[Trainer]
ORDER BY LastName, FirstName;
""";

            var items = await conn.QueryAsync<TrainerAdminListItem>(new CommandDefinition(sql, cancellationToken: ct));
            return Results.Ok(items);
        })
        .RequireAuthorization("Formation");

        admin.MapGet("/trainers/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);
            var command = new CommandDefinition(TrainerDetailSql, new { id }, cancellationToken: ct);
            var trainer = await conn.QuerySingleOrDefaultAsync<TrainerAdminDetail>(command);
            return trainer is null ? Results.NotFound() : Results.Ok(trainer);
        })
        .RequireAuthorization("Formation");

        admin.MapPost("/trainers", async (IDbConnection conn, TrainerCreateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateTrainer(dto.FirstName, dto.LastName, dto.Email);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            await EnsureConnectionOpenAsync(conn, ct);

            const string duplicateSql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Email = @Email;";
            var duplicate = await conn.ExecuteScalarAsync<int>(new CommandDefinition(duplicateSql, new { dto.Email }, cancellationToken: ct));
            if (duplicate > 0)
            {
                return Results.Conflict(new { message = "Un formateur avec cet e-mail existe déjà." });
            }

            const string insertSql = """
INSERT INTO dbo.[Trainer] (FirstName, LastName, Email)
VALUES (@FirstName, @LastName, @Email);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

            var insertCommand = new CommandDefinition(insertSql, new
            {
                dto.FirstName,
                dto.LastName,
                dto.Email
            }, cancellationToken: ct);

            var newId = await conn.ExecuteScalarAsync<int>(insertCommand);
            var detailCommand = new CommandDefinition(TrainerDetailSql, new { id = newId }, cancellationToken: ct);
            var created = await conn.QuerySingleAsync<TrainerAdminDetail>(detailCommand);
            return Results.Created($"/_api/admin/trainers/{newId}", created);
        })
        .RequireAuthorization("Formation");

        admin.MapPut("/trainers/{id:int}", async (IDbConnection conn, int id, TrainerUpdateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateTrainer(dto.FirstName, dto.LastName, dto.Email);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            await EnsureConnectionOpenAsync(conn, ct);

            const string duplicateSql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Email = @Email AND Id <> @Id;";
            var duplicate = await conn.ExecuteScalarAsync<int>(new CommandDefinition(duplicateSql, new { dto.Email, Id = id }, cancellationToken: ct));
            if (duplicate > 0)
            {
                return Results.Conflict(new { message = "Un formateur avec cet e-mail existe déjà." });
            }

            const string updateSql = """
UPDATE dbo.[Trainer]
SET FirstName = @FirstName,
    LastName = @LastName,
    Email = @Email
WHERE Id = @Id;
""";

            var updateCommand = new CommandDefinition(updateSql, new
            {
                Id = id,
                dto.FirstName,
                dto.LastName,
                dto.Email
            }, cancellationToken: ct);

            var affected = await conn.ExecuteAsync(updateCommand);
            if (affected == 0)
            {
                return Results.NotFound();
            }

            var detailCommand = new CommandDefinition(TrainerDetailSql, new { id }, cancellationToken: ct);
            var updated = await conn.QuerySingleAsync<TrainerAdminDetail>(detailCommand);
            return Results.Ok(updated);
        })
        .RequireAuthorization("Formation");

        admin.MapDelete("/trainers/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);

            const string usageSql = "SELECT COUNT(1) FROM dbo.[Session] WHERE TrainerId = @Id;";
            var usageCount = await conn.ExecuteScalarAsync<int>(new CommandDefinition(usageSql, new { Id = id }, cancellationToken: ct));
            if (usageCount > 0)
            {
                return Results.Conflict(new { message = "Impossible de supprimer ce formateur car il est utilisé par au moins une session." });
            }

            const string deleteSql = "DELETE FROM dbo.[Trainer] WHERE Id = @Id;";
            var deleted = await conn.ExecuteAsync(new CommandDefinition(deleteSql, new { Id = id }, cancellationToken: ct));
            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        })
        .RequireAuthorization("Formation");

        admin.MapGet("/sessions", async (IDbConnection conn, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);

            const string sql = """
SELECT
    s.Id,
    s.CourseId,
    c.Title AS CourseTitle,
    s.TrainerId,
    CASE WHEN t.Id IS NULL THEN NULL ELSE (t.FirstName + ' ' + t.LastName) END AS TrainerName,
    s.StartDate,
    s.DurationHours,
    s.DeliveryMode,
    s.SeatsTotal,
    s.SeatsTaken
FROM dbo.[Session] s
JOIN dbo.[Course] c ON c.Id = s.CourseId
LEFT JOIN dbo.[Trainer] t ON t.Id = s.TrainerId
ORDER BY s.StartDate DESC;
""";

            var items = await conn.QueryAsync<SessionAdminListItem>(new CommandDefinition(sql, cancellationToken: ct));
            return Results.Ok(items);
        })
        .RequireAuthorization("Formation");

        admin.MapGet("/sessions/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);
            var command = new CommandDefinition(SessionDetailSql, new { id }, cancellationToken: ct);
            var session = await conn.QuerySingleOrDefaultAsync<SessionAdminDetail>(command);
            return session is null ? Results.NotFound() : Results.Ok(session);
        })
        .RequireAuthorization("Formation");

        admin.MapPost("/sessions", async (IDbConnection conn, SessionCreateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateSession(dto.DeliveryMode, dto.DurationHours, dto.SeatsTotal);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            await EnsureConnectionOpenAsync(conn, ct);

            using var transaction = conn.BeginTransaction();

            const string courseSql = "SELECT COUNT(1) FROM dbo.[Course] WHERE Id = @CourseId;";
            var courseExists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(courseSql, new { dto.CourseId }, transaction, cancellationToken: ct));
            if (courseExists == 0)
            {
                transaction.Rollback();
                return Results.BadRequest(new { message = "Le cours spécifié n'existe pas." });
            }

            if (dto.TrainerId is int trainerId)
            {
                const string trainerSql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Id = @TrainerId;";
                var trainerExists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(trainerSql, new { TrainerId = trainerId }, transaction, cancellationToken: ct));
                if (trainerExists == 0)
                {
                    transaction.Rollback();
                    return Results.BadRequest(new { message = "Le formateur spécifié n'existe pas." });
                }
            }

            const string insertSql = """
INSERT INTO dbo.[Session] (CourseId, TrainerId, StartDate, DurationHours, DeliveryMode, SeatsTotal, SeatsTaken)
VALUES (@CourseId, @TrainerId, @StartDate, @DurationHours, @DeliveryMode, @SeatsTotal, 0);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

            var insertCommand = new CommandDefinition(insertSql, new
            {
                dto.CourseId,
                dto.TrainerId,
                dto.StartDate,
                dto.DurationHours,
                dto.DeliveryMode,
                dto.SeatsTotal
            }, transaction, cancellationToken: ct);

            var newId = await conn.ExecuteScalarAsync<int>(insertCommand);
            var detailCommand = new CommandDefinition(SessionDetailSql, new { id = newId }, transaction, cancellationToken: ct);
            var created = await conn.QuerySingleAsync<SessionAdminDetail>(detailCommand);

            transaction.Commit();
            return Results.Created($"/_api/admin/sessions/{newId}", created);
        })
        .RequireAuthorization("Formation");

        admin.MapPut("/sessions/{id:int}", async (IDbConnection conn, int id, SessionUpdateDto dto, CancellationToken ct) =>
        {
            var (ok, error) = Validation.ValidateSession(dto.DeliveryMode, dto.DurationHours, dto.SeatsTotal, dto.SeatsTaken);
            if (!ok)
            {
                return Results.BadRequest(new { message = error });
            }

            await EnsureConnectionOpenAsync(conn, ct);
            using var transaction = conn.BeginTransaction();

            const string existsSql = "SELECT COUNT(1) FROM dbo.[Session] WHERE Id = @Id;";
            var exists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(existsSql, new { Id = id }, transaction, cancellationToken: ct));
            if (exists == 0)
            {
                transaction.Rollback();
                return Results.NotFound();
            }

            const string courseSql = "SELECT COUNT(1) FROM dbo.[Course] WHERE Id = @CourseId;";
            var courseExists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(courseSql, new { dto.CourseId }, transaction, cancellationToken: ct));
            if (courseExists == 0)
            {
                transaction.Rollback();
                return Results.BadRequest(new { message = "Le cours spécifié n'existe pas." });
            }

            if (dto.TrainerId is int trainerId)
            {
                const string trainerSql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Id = @TrainerId;";
                var trainerExists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(trainerSql, new { TrainerId = trainerId }, transaction, cancellationToken: ct));
                if (trainerExists == 0)
                {
                    transaction.Rollback();
                    return Results.BadRequest(new { message = "Le formateur spécifié n'existe pas." });
                }
            }

            const string updateSql = """
UPDATE dbo.[Session]
SET CourseId = @CourseId,
    TrainerId = @TrainerId,
    StartDate = @StartDate,
    DurationHours = @DurationHours,
    DeliveryMode = @DeliveryMode,
    SeatsTotal = @SeatsTotal,
    SeatsTaken = @SeatsTaken
WHERE Id = @Id;
""";

            var updateCommand = new CommandDefinition(updateSql, new
            {
                Id = id,
                dto.CourseId,
                dto.TrainerId,
                dto.StartDate,
                dto.DurationHours,
                dto.DeliveryMode,
                dto.SeatsTotal,
                dto.SeatsTaken
            }, transaction, cancellationToken: ct);

            await conn.ExecuteAsync(updateCommand);

            var detailCommand = new CommandDefinition(SessionDetailSql, new { id }, transaction, cancellationToken: ct);
            var updated = await conn.QuerySingleAsync<SessionAdminDetail>(detailCommand);

            transaction.Commit();
            return Results.Ok(updated);
        })
        .RequireAuthorization("Formation");

        admin.MapDelete("/sessions/{id:int}", async (IDbConnection conn, int id, CancellationToken ct) =>
        {
            await EnsureConnectionOpenAsync(conn, ct);
            using var transaction = conn.BeginTransaction();

            const string deleteSql = "DELETE FROM dbo.[Session] WHERE Id = @Id;";
            var deleted = await conn.ExecuteAsync(new CommandDefinition(deleteSql, new { Id = id }, transaction, cancellationToken: ct));
            if (deleted == 0)
            {
                transaction.Rollback();
                return Results.NotFound();
            }

            transaction.Commit();
            return Results.NoContent();
        })
        .RequireAuthorization("Formation");

        admin.MapGet("/participants", async (IParticipantAdminService participantService, CancellationToken ct) =>
            {
                var participants = await participantService.ListAsync(ct);
                return Results.Ok(participants);
            })
            .RequireAuthorization("Participants");

        admin.MapGet("/participants/{id:int}", async (IParticipantAdminService participantService, int id, CancellationToken ct) =>
            {
                var detail = await participantService.GetDetailAsync(id, ct);
                return detail is null ? Results.NotFound() : Results.Ok(detail);
            })
            .RequireAuthorization("Participants");

        admin.MapPut("/participants/{id:int}/note", async (IParticipantAdminService participantService, int id, ParticipantNoteUpdateDto dto, CancellationToken ct) =>
            {
                var normalized = NormalizeAdminNote(dto?.Note);
                var updated = await participantService.UpdateNoteAsync(id, normalized, ct);
                return updated ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization("Participants");

        return endpoints;
    }

    private static async Task EnsureConnectionOpenAsync(IDbConnection connection, CancellationToken cancellationToken)
    {
        if (connection is DbConnection dbConnection)
        {
            if (dbConnection.State != ConnectionState.Open)
                await dbConnection.OpenAsync(cancellationToken);

            return;
        }

        if (connection.State != ConnectionState.Open)
            connection.Open();
    }

    private static string? NormalizeAdminNote(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length > 1024 ? trimmed[..1024] : trimmed;
    }

}

