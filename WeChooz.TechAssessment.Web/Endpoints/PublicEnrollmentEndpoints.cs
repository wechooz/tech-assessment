using System.Data.Common;
using System.Net;
using System.Net.Mail;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Dapper;
using Microsoft.Net.Http.Headers;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class PublicEnrollmentEndpoints
{
    public static IEndpointRouteBuilder MapPublicEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/_api/public/sessions/{id:int}/enroll", async (HttpContext httpContext, DbConnection conn, int id, EnrollmentRequest request, CancellationToken ct) =>
            {
                if (request is null)
                {
                    return Results.BadRequest(new { message = "Requete invalide." });
                }

                var firstNameRaw = request.FirstName?.Trim();
                if (string.IsNullOrWhiteSpace(firstNameRaw))
                {
                    return Results.BadRequest(new { message = "Veuillez renseigner un prenom." });
                }
                var firstName = NormalizePersonField(firstNameRaw, 100);

                var lastNameRaw = request.LastName?.Trim();
                if (string.IsNullOrWhiteSpace(lastNameRaw))
                {
                    return Results.BadRequest(new { message = "Veuillez renseigner un nom." });
                }
                var lastName = NormalizePersonField(lastNameRaw, 100);

                var email = request.Email?.Trim();
                if (string.IsNullOrWhiteSpace(email) || email.Length > 256 || !IsValidEmail(email))
                {
                    return Results.BadRequest(new { message = "Veuillez fournir une adresse email valide." });
                }

                var companyName = NormalizeCompanyName(request.CompanyName);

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
                    var seatsLeft = Math.Max(0, seatsLeftBefore);
                    var redirectUrl = BuildRedirectUrl(id, true, seatsLeft);
                    if (PrefersHtmlRedirect(httpContext))
                    {
                        return Results.Redirect(redirectUrl);
                    }

                    var response = new EnrollmentResponse(id, participantId, true, seatsLeft, redirectUrl);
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

                var remaining = Math.Max(0, seatsLeftBefore - 1);
                var successRedirectUrl = BuildRedirectUrl(id, false, remaining);
                if (PrefersHtmlRedirect(httpContext))
                {
                    return Results.Redirect(successRedirectUrl);
                }

                var responseSuccess = new EnrollmentResponse(id, participantId, false, remaining, successRedirectUrl);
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
    CompanyName = @companyName,
    UpdatedAt = SYSUTCDATETIME()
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

    private static string NormalizePersonField(string value, int maxLength)
    {
        var normalized = Regex.Replace(value, @"\s+", " ").Trim();
        if (normalized.Length > maxLength)
        {
            normalized = normalized[..maxLength];
        }
        return normalized;
    }

    private static string? NormalizeCompanyName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var sanitized = Regex.Replace(value, @"\s+", " ").Trim();
        if (sanitized.Length > 200)
        {
            sanitized = sanitized[..200];
        }

        return sanitized;
    }

    private static bool PrefersHtmlRedirect(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderNames.Accept, out var accept))
        {
            return false;
        }

        foreach (var value in accept)
        {
            if (value?.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static string BuildRedirectUrl(int sessionId, bool alreadyEnrolled, int seatsLeft)
    {
        var status = alreadyEnrolled ? "already" : "success";
        var query = $"sessionId={sessionId}&status={status}&seatsLeft={Math.Max(0, seatsLeft)}";
        return $"/inscription/success?{query}";
    }
}

file sealed record EnrollmentRequest(string FirstName, string LastName, string Email, string? CompanyName);

file sealed record EnrollmentResponse(int SessionId, int ParticipantId, bool AlreadyEnrolled, int SeatsLeft, string RedirectUrl);

file sealed record SessionSeats(int SeatsTotal, int SeatsTaken);
