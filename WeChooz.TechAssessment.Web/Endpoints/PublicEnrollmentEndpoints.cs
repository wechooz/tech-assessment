using System.Data.Common;
using System.Net.Mail;
using Dapper;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class PublicEnrollmentEndpoints
{
    public static IEndpointRouteBuilder MapPublicEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/_api/public/sessions/{id:int}/enroll", async (DbConnection conn, int id, EnrollmentRequest request, CancellationToken ct) =>
            {
                if (request is null)
                {
                    return Results.BadRequest(new { message = "Requete invalide." });
                }

                var firstName = request.FirstName?.Trim();
                if (string.IsNullOrWhiteSpace(firstName))
                {
                    return Results.BadRequest(new { message = "Veuillez renseigner un prenom." });
                }

                var lastName = request.LastName?.Trim();
                if (string.IsNullOrWhiteSpace(lastName))
                {
                    return Results.BadRequest(new { message = "Veuillez renseigner un nom." });
                }

                var email = request.Email?.Trim();
                if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                {
                    return Results.BadRequest(new { message = "Veuillez fournir une adresse email valide." });
                }

                var companyName = string.IsNullOrWhiteSpace(request.CompanyName?.Trim())
                    ? null
                    : request.CompanyName!.Trim();

                await conn.OpenAsync(ct);
                await using var tx = await conn.BeginTransactionAsync(ct);

                var participantId = await UpsertParticipantAsync(conn, tx, firstName, lastName, email, companyName, ct);

                var session = await conn.QuerySingleOrDefaultAsync<SessionSeats>(
                    new CommandDefinition(
                        @"SELECT SeatsTotal, SeatsTaken
                          FROM dbo.[Session] WITH (UPDLOCK, HOLDLOCK)
                          WHERE Id = @sessionId;",
                        new { sessionId = id },
                        transaction: tx,
                        cancellationToken: ct));

                if (session is null)
                {
                    await tx.RollbackAsync(ct);
                    return Results.NotFound(new { message = "Session introuvable." });
                }

                var alreadyEnrolled = await conn.ExecuteScalarAsync<int>(
                    new CommandDefinition(
                        @"SELECT COUNT(1)
                          FROM dbo.[Enrollment]
                          WHERE SessionId = @sessionId AND ParticipantId = @participantId;",
                        new { sessionId = id, participantId },
                        transaction: tx,
                        cancellationToken: ct)) > 0;

                var seatsLeftBefore = session.SeatsTotal - session.SeatsTaken;

                if (alreadyEnrolled)
                {
                    await tx.CommitAsync(ct);
                    var response = new EnrollmentResponse(id, participantId, true, Math.Max(0, seatsLeftBefore));
                    return Results.Ok(response);
                }

                if (seatsLeftBefore <= 0)
                {
                    await tx.RollbackAsync(ct);
                    return Results.Conflict(new { message = "Il n'y a plus de places disponibles pour cette session." });
                }

                await conn.ExecuteAsync(
                    new CommandDefinition(
                        @"INSERT INTO dbo.[Enrollment] (SessionId, ParticipantId)
                          VALUES (@sessionId, @participantId);",
                        new { sessionId = id, participantId },
                        transaction: tx,
                        cancellationToken: ct));

                await conn.ExecuteAsync(
                    new CommandDefinition(
                        @"UPDATE dbo.[Session]
                          SET SeatsTaken = SeatsTaken + 1
                          WHERE Id = @sessionId;",
                        new { sessionId = id },
                        transaction: tx,
                        cancellationToken: ct));

                await tx.CommitAsync(ct);

                var responseSuccess = new EnrollmentResponse(id, participantId, false, Math.Max(0, seatsLeftBefore - 1));
                return Results.Ok(responseSuccess);
            })
            .WithName("Public_EnrollInSession")
            .WithOpenApi();

        return app;
    }

    private static async Task<int> UpsertParticipantAsync(DbConnection conn, DbTransaction tx, string firstName, string lastName, string email, string? companyName, CancellationToken ct)
    {
        const string findSql = @"SELECT TOP(1) Id FROM dbo.[Participant] WHERE LOWER(Email) = LOWER(@email);";

        var existingId = await conn.QuerySingleOrDefaultAsync<int?>(
            new CommandDefinition(findSql, new { email }, transaction: tx, cancellationToken: ct));

        if (existingId.HasValue)
        {
            const string updateSql = @"
UPDATE dbo.[Participant]
SET FirstName = @firstName,
    LastName = @lastName,
    CompanyName = @companyName
WHERE Id = @id;";

            await conn.ExecuteAsync(
                new CommandDefinition(updateSql, new { firstName, lastName, companyName, id = existingId.Value }, transaction: tx, cancellationToken: ct));

            return existingId.Value;
        }

        const string insertSql = @"
INSERT INTO dbo.[Participant] (FirstName, LastName, Email, CompanyName)
VALUES (@firstName, @lastName, @email, @companyName);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var newId = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(insertSql, new { firstName, lastName, email, companyName }, transaction: tx, cancellationToken: ct));

        return newId;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

file sealed record EnrollmentRequest(string FirstName, string LastName, string Email, string? CompanyName);

file sealed record EnrollmentResponse(int SessionId, int ParticipantId, bool AlreadyEnrolled, int SeatsLeft);

file sealed record SessionSeats(int SeatsTotal, int SeatsTaken);
