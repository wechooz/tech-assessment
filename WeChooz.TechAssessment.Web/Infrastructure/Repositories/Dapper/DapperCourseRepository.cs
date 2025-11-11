using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Sql;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal sealed class DapperCourseRepository : DapperRepositoryBase, ICourseRepository
{
    public DapperCourseRepository(DbConnection connection)
        : base(connection)
    {
    }

    public async Task<IReadOnlyList<CourseAdminListItem>> ListAsync(CancellationToken cancellationToken)
    {
        const string sql = """
SELECT Id, Title, Audience, DeliveryMode
FROM dbo.[Course]
ORDER BY Title;
""";
        await EnsureConnectionOpenAsync(cancellationToken);
        var items = await Connection.QueryAsync<CourseAdminListItem>(CreateCommand(sql));
        return items.ToList();
    }

    public async Task<CourseAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);
        var sql = SqlFragments.CourseDetail();
        return await Connection.QuerySingleOrDefaultAsync<CourseAdminDetail>(CreateCommand(sql, new { Id = id }));
    }

    public async Task<CourseAdminDetail> CreateAsync(CourseWriteModel course, CancellationToken cancellationToken)
    {
        const string insertSql = """
INSERT INTO dbo.[Course] (Title, ShortDescription, LongDescriptionMarkdown, LongDescriptionHtml, Audience, DeliveryMode, DurationDays, MaxCapacity, DefaultTrainerId)
VALUES (@Title, @ShortDescription, @LongDescriptionMarkdown, @LongDescriptionHtml, @Audience, @DeliveryMode, @DurationDays, @MaxCapacity, @DefaultTrainerId);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var newId = await Connection.ExecuteScalarAsync<int>(CreateCommand(insertSql, new
        {
            course.Title,
            course.ShortDescription,
            course.LongDescriptionMarkdown,
            course.LongDescriptionHtml,
            course.Audience,
            course.DeliveryMode,
            course.DurationDays,
            course.MaxCapacity,
            course.DefaultTrainerId
        }));

        var created = await GetDetailAsync(newId, cancellationToken);
        return created ?? throw new InvalidOperationException("Unable to load created course.");
    }

    public async Task<CourseAdminDetail?> UpdateAsync(int id, CourseWriteModel course, CancellationToken cancellationToken)
    {
        const string updateSql = """
UPDATE dbo.[Course]
SET Title = @Title,
    ShortDescription = @ShortDescription,
    LongDescriptionMarkdown = @LongDescriptionMarkdown,
    LongDescriptionHtml = @LongDescriptionHtml,
    Audience = @Audience,
    DeliveryMode = @DeliveryMode,
    DurationDays = @DurationDays,
    MaxCapacity = @MaxCapacity,
    DefaultTrainerId = @DefaultTrainerId
WHERE Id = @Id;
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var affected = await Connection.ExecuteAsync(CreateCommand(updateSql, new
        {
            Id = id,
            course.Title,
            course.ShortDescription,
            course.LongDescriptionMarkdown,
            course.LongDescriptionHtml,
            course.Audience,
            course.DeliveryMode,
            course.DurationDays,
            course.MaxCapacity,
            course.DefaultTrainerId
        }));

        if (affected == 0)
        {
            return null;
        }

        return await GetDetailAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string deleteSql = "DELETE FROM dbo.[Course] WHERE Id = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var affected = await Connection.ExecuteAsync(CreateCommand(deleteSql, new { Id = id }));
        return affected > 0;
    }

    public async Task<bool> HasSessionsAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.[Session] WHERE CourseId = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var count = await Connection.ExecuteScalarAsync<int>(CreateCommand(sql, new { Id = id }));
        return count > 0;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.[Course] WHERE Id = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var count = await Connection.ExecuteScalarAsync<int>(CreateCommand(sql, new { Id = id }));
        return count > 0;
    }
}
