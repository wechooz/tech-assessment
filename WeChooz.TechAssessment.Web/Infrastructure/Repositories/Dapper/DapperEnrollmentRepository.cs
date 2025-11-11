using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal sealed class DapperEnrollmentRepository : DapperRepositoryBase, IEnrollmentRepository
{
    public DapperEnrollmentRepository(DbConnection connection)
        : base(connection)
    {
    }

    public async Task<EnrollmentOperationResult> EnrollAsync(int sessionId, EnrollmentRequestData request, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);
        await using var transaction = await Connection.BeginTransactionAsync(cancellationToken);

        var participantId = await UpsertParticipantAsync(request, transaction, cancellationToken);
        var session = await Connection.QuerySingleOrDefaultAsync<SessionSeats>(CreateCommand(
            @"SELECT SeatsTotal, SeatsTaken
              FROM dbo.[Session] WITH (UPDLOCK, HOLDLOCK)
              WHERE Id = @SessionId;",
            new { SessionId = sessionId },
            transaction));

        if (session is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new EnrollmentOperationResult(EnrollmentStatus.SessionNotFound, participantId, 0);
        }

        var alreadyEnrolled = await Connection.ExecuteScalarAsync<int>(CreateCommand(
            @"SELECT COUNT(1)
              FROM dbo.[Enrollment]
              WHERE SessionId = @SessionId AND ParticipantId = @ParticipantId;",
            new { SessionId = sessionId, ParticipantId = participantId },
            transaction)) > 0;

        var seatsLeftBefore = session.SeatsTotal - session.SeatsTaken;

        if (alreadyEnrolled)
        {
            await transaction.CommitAsync(cancellationToken);
            return new EnrollmentOperationResult(
                EnrollmentStatus.AlreadyEnrolled,
                participantId,
                Math.Max(0, seatsLeftBefore));
        }

        if (seatsLeftBefore <= 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new EnrollmentOperationResult(
                EnrollmentStatus.NoSeatsAvailable,
                participantId,
                Math.Max(0, seatsLeftBefore));
        }

        await Connection.ExecuteAsync(CreateCommand(
            @"INSERT INTO dbo.[Enrollment] (SessionId, ParticipantId)
              VALUES (@SessionId, @ParticipantId);",
            new { SessionId = sessionId, ParticipantId = participantId },
            transaction));

        await Connection.ExecuteAsync(CreateCommand(
            @"UPDATE dbo.[Session]
              SET SeatsTaken = SeatsTaken + 1
              WHERE Id = @SessionId;",
            new { SessionId = sessionId },
            transaction));

        await transaction.CommitAsync(cancellationToken);

        var remaining = Math.Max(0, seatsLeftBefore - 1);
        return new EnrollmentOperationResult(EnrollmentStatus.Success, participantId, remaining);
    }

    private async Task<int> UpsertParticipantAsync(EnrollmentRequestData request, DbTransaction transaction, CancellationToken cancellationToken)
    {
        var existingId = await Connection.QuerySingleOrDefaultAsync<int?>(CreateCommand(
            "SELECT TOP(1) Id FROM dbo.[Participant] WHERE LOWER(Email) = LOWER(@Email);",
            new { request.Email },
            transaction));

        if (existingId.HasValue)
        {
            const string updateSql = @"
UPDATE dbo.[Participant]
SET FirstName = @FirstName,
    LastName = @LastName,
    CompanyName = @CompanyName,
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = @Id;";

            await Connection.ExecuteAsync(CreateCommand(updateSql, new
            {
                Id = existingId.Value,
                request.FirstName,
                request.LastName,
                request.CompanyName
            }, transaction));

            return existingId.Value;
        }

        const string insertSql = @"
INSERT INTO dbo.[Participant] (FirstName, LastName, Email, CompanyName)
VALUES (@FirstName, @LastName, @Email, @CompanyName);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var newId = await Connection.ExecuteScalarAsync<int>(CreateCommand(insertSql, new
        {
            request.FirstName,
            request.LastName,
            request.Email,
            request.CompanyName
        }, transaction));

        return newId;
    }

    private sealed record SessionSeats(int SeatsTotal, int SeatsTaken);
}
