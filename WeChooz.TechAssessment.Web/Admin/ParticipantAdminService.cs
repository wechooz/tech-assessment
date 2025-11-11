using System.Data;
using System.Data.Common;
using Dapper;
using WeChooz.TechAssessment.Web.Admin.Dto;

namespace WeChooz.TechAssessment.Web.Admin;

public interface IParticipantAdminService
{
    Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken);
    Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken);
}

internal sealed class ParticipantAdminService(IDbConnection connection) : IParticipantAdminService
{
    private readonly IDbConnection _connection = connection;

    public async Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);

        const string sql = """
SELECT
    p.Id,
    p.FirstName,
    p.LastName,
    p.Email,
    p.CompanyName,
    p.AdminNote,
    p.CreatedAt,
    p.UpdatedAt,
    ISNULL(stats.EnrollmentCount, 0) AS EnrollmentCount,
    lastEnroll.LastSessionStartDate,
    lastEnroll.LastSessionTitle
FROM dbo.[Participant] AS p
OUTER APPLY (
    SELECT COUNT(*) AS EnrollmentCount
    FROM dbo.[Enrollment] AS e
    WHERE e.ParticipantId = p.Id
) AS stats
OUTER APPLY (
    SELECT TOP(1)
        s.StartDate AS LastSessionStartDate,
        c.Title AS LastSessionTitle
    FROM dbo.[Enrollment] AS e
    JOIN dbo.[Session] AS s ON s.Id = e.SessionId
    JOIN dbo.[Course] AS c ON c.Id = s.CourseId
    WHERE e.ParticipantId = p.Id
    ORDER BY s.StartDate DESC
) AS lastEnroll
ORDER BY p.LastName, p.FirstName;
""";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var participants = await _connection.QueryAsync<ParticipantAdminListItem>(command);
        return participants.ToList();
    }

    public async Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);

        const string detailSql = """
SELECT
    p.Id,
    p.FirstName,
    p.LastName,
    p.Email,
    p.CompanyName,
    p.AdminNote,
    p.CreatedAt,
    p.UpdatedAt,
    ISNULL(stats.EnrollmentCount, 0) AS EnrollmentCount,
    lastEnroll.LastSessionStartDate,
    lastEnroll.LastSessionTitle
FROM dbo.[Participant] AS p
OUTER APPLY (
    SELECT COUNT(*) AS EnrollmentCount
    FROM dbo.[Enrollment] AS e
    WHERE e.ParticipantId = p.Id
) AS stats
OUTER APPLY (
    SELECT TOP(1)
        s.StartDate AS LastSessionStartDate,
        c.Title AS LastSessionTitle
    FROM dbo.[Enrollment] AS e
    JOIN dbo.[Session] AS s ON s.Id = e.SessionId
    JOIN dbo.[Course] AS c ON c.Id = s.CourseId
    WHERE e.ParticipantId = p.Id
    ORDER BY s.StartDate DESC
) AS lastEnroll
WHERE p.Id = @Id;
""";

        var detailRow = await _connection.QuerySingleOrDefaultAsync<ParticipantAdminDetailRow>(
            new CommandDefinition(detailSql, new { Id = id }, cancellationToken: cancellationToken));

        if (detailRow is null)
        {
            return null;
        }

        const string enrollmentSql = """
SELECT
    e.SessionId,
    c.Title AS CourseTitle,
    s.StartDate,
    s.DeliveryMode
FROM dbo.[Enrollment] AS e
JOIN dbo.[Session] AS s ON s.Id = e.SessionId
JOIN dbo.[Course] AS c ON c.Id = s.CourseId
WHERE e.ParticipantId = @Id
ORDER BY s.StartDate DESC;
""";

        var enrollmentCommand = new CommandDefinition(enrollmentSql, new { Id = id }, cancellationToken: cancellationToken);
        var enrollments = await _connection.QueryAsync<ParticipantEnrollmentHistoryItem>(enrollmentCommand);

        return new ParticipantAdminDetail(
            detailRow.Id,
            detailRow.FirstName,
            detailRow.LastName,
            detailRow.Email,
            detailRow.CompanyName,
            detailRow.AdminNote,
            detailRow.CreatedAt,
            detailRow.UpdatedAt,
            detailRow.EnrollmentCount,
            detailRow.LastSessionStartDate,
            detailRow.LastSessionTitle,
            enrollments.ToList());
    }

    public async Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);

        const string sql = """
UPDATE dbo.[Participant]
SET AdminNote = @Note,
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = @Id;
""";

        var affected = await _connection.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id, Note = note }, cancellationToken: cancellationToken));

        return affected > 0;
    }

    private async Task EnsureConnectionOpenAsync(CancellationToken cancellationToken)
    {
        if (_connection is DbConnection dbConnection)
        {
            if (dbConnection.State != ConnectionState.Open)
                await dbConnection.OpenAsync(cancellationToken);

            return;
        }

        if (_connection.State != ConnectionState.Open)
            _connection.Open();
    }

    private sealed record ParticipantAdminDetailRow(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string? CompanyName,
        string? AdminNote,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int EnrollmentCount,
        DateTime? LastSessionStartDate,
        string? LastSessionTitle);
}
