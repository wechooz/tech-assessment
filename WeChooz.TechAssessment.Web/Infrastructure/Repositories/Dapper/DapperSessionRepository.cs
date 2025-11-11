using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Mapping;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Sql;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;
using WeChooz.TechAssessment.Web.Public.Dto;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal sealed class DapperSessionRepository : DapperRepositoryBase, ISessionRepository
{
    private static readonly IReadOnlyDictionary<string, string> PublicSortColumns = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [Sorting.Public.StartDate] = "s.StartDate",
        [Sorting.Public.Title] = "c.Title"
    };

    public DapperSessionRepository(DbConnection connection)
        : base(connection)
    {
    }

    public async Task<PagedResult<SessionListItemDto>> SearchPublicSessionsAsync(
        PublicSessionFilters filters,
        int pageNumber,
        int pageSize,
        string sortBy,
        string sortDirection,
        CancellationToken cancellationToken)
    {
        var offset = (pageNumber - Paging.DefaultPage) * pageSize;
        var orderClause = SqlFragments.OrderBySafe(sortBy, PublicSortColumns, sortDirection, Sorting.Public.DefaultColumn);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine(SqlFragments.PublicSessionsBase());
        sqlBuilder.AppendLine(orderClause);
        sqlBuilder.AppendLine("OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY;");

        await EnsureConnectionOpenAsync(cancellationToken);
        var rows = (await Connection.QueryAsync<PublicSessionPagedRow>(CreateCommand(sqlBuilder.ToString(), new
        {
            audience = filters.Audience,
            mode = filters.Mode,
            startFrom = filters.StartFrom,
            startTo = filters.StartTo,
            offset,
            take = pageSize
        }))).ToList();

        var total = rows.FirstOrDefault()?.Total ?? 0;
        var items = rows
            .Select(row => row.ToDto())
            .ToList();

        return new PagedResult<SessionListItemDto>(items, total, pageNumber, pageSize);
    }

    public async Task<IReadOnlyList<SessionListItemDto>> ListPublicSessionsAsync(
        string? audience,
        string? mode,
        DateTime? startFrom,
        DateTime? startTo,
        CancellationToken cancellationToken)
    {
        var sql = new StringBuilder();
        sql.AppendLine(SqlFragments.PublicSessionsList());
        sql.AppendLine(SqlFragments.OrderByAscending("s.StartDate") + ";");

        await EnsureConnectionOpenAsync(cancellationToken);
        var rows = await Connection.QueryAsync<PublicSessionRow>(CreateCommand(sql.ToString(), new
        {
            audience,
            mode,
            startFrom,
            startTo
        }));

        return rows.Select(row => row.ToDto()).ToList();
    }

    public async Task<SessionDetailDto?> GetPublicSessionDetailAsync(int id, CancellationToken cancellationToken)
    {
        var sql = SqlFragments.PublicSessionDetail();

        await EnsureConnectionOpenAsync(cancellationToken);
        return await Connection.QuerySingleOrDefaultAsync<SessionDetailDto>(CreateCommand(sql, new { id }));
    }

    public async Task<IReadOnlyList<SessionAdminListItem>> ListAdminSessionsAsync(CancellationToken cancellationToken)
    {
        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine(SqlFragments.SessionAdminList());
        sqlBuilder.AppendLine(SqlFragments.OrderByDescending("s.StartDate") + ";");

        await EnsureConnectionOpenAsync(cancellationToken);
        var rows = await Connection.QueryAsync<SessionAdminListItem>(CreateCommand(sqlBuilder.ToString()));
        return rows.ToList();
    }

    public async Task<SessionAdminDetail?> GetAdminSessionDetailAsync(int id, CancellationToken cancellationToken)
    {
        var sql = SqlFragments.SessionDetail();
        await EnsureConnectionOpenAsync(cancellationToken);
        return await Connection.QuerySingleOrDefaultAsync<SessionAdminDetail>(CreateCommand(sql, new { Id = id }));
    }

    public async Task<SessionAdminDetail> CreateAdminSessionAsync(SessionWriteModel session, CancellationToken cancellationToken)
    {
        const string insertSql = """
INSERT INTO dbo.[Session] (CourseId, TrainerId, StartDate, DurationHours, DeliveryMode, SeatsTotal, SeatsTaken)
VALUES (@CourseId, @TrainerId, @StartDate, @DurationHours, @DeliveryMode, @SeatsTotal, @SeatsTaken);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        await using var transaction = await Connection.BeginTransactionAsync(cancellationToken);

        var newId = await Connection.ExecuteScalarAsync<int>(CreateCommand(insertSql, new
        {
            session.CourseId,
            session.TrainerId,
            session.StartDate,
            session.DurationHours,
            session.DeliveryMode,
            session.SeatsTotal,
            session.SeatsTaken
        }, transaction));

        var detail = await Connection.QuerySingleAsync<SessionAdminDetail>(
            CreateCommand(SqlFragments.SessionDetail(), new { Id = newId }, transaction));
        await transaction.CommitAsync(cancellationToken);

        return detail;
    }

    public async Task<SessionAdminDetail?> UpdateAdminSessionAsync(int id, SessionWriteModel session, CancellationToken cancellationToken)
    {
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

        await EnsureConnectionOpenAsync(cancellationToken);
        await using var transaction = await Connection.BeginTransactionAsync(cancellationToken);

        var affected = await Connection.ExecuteAsync(CreateCommand(updateSql, new
        {
            Id = id,
            session.CourseId,
            session.TrainerId,
            session.StartDate,
            session.DurationHours,
            session.DeliveryMode,
            session.SeatsTotal,
            session.SeatsTaken
        }, transaction));

        if (affected == 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        var detail = await Connection.QuerySingleAsync<SessionAdminDetail>(
            CreateCommand(SqlFragments.SessionDetail(), new { Id = id }, transaction));
        await transaction.CommitAsync(cancellationToken);

        return detail;
    }

    public async Task<bool> DeleteAdminSessionAsync(int id, CancellationToken cancellationToken)
    {
        const string deleteSql = "DELETE FROM dbo.[Session] WHERE Id = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        await using var transaction = await Connection.BeginTransactionAsync(cancellationToken);

        var affected = await Connection.ExecuteAsync(
            CreateCommand(deleteSql, new { Id = id }, transaction));
        if (affected == 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
