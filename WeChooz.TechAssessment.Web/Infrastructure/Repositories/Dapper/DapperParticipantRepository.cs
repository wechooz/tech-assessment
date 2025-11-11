using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Mapping;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Sql;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal sealed class DapperParticipantRepository : DapperRepositoryBase, IParticipantRepository
{
    public DapperParticipantRepository(DbConnection connection)
        : base(connection)
    {
    }

    public async Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken)
    {
        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine(SqlFragments.ParticipantList());
        sqlBuilder.AppendLine("ORDER BY p.LastName, p.FirstName;");

        await EnsureConnectionOpenAsync(cancellationToken);
        var rows = await Connection.QueryAsync<ParticipantAdminListItem>(CreateCommand(sqlBuilder.ToString()));
        return rows.ToList();
    }

    public async Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);

        var detailRow = await Connection.QuerySingleOrDefaultAsync<ParticipantAdminDetailRow>(
            CreateCommand(SqlFragments.ParticipantDetail(), new { Id = id }));

        if (detailRow is null)
        {
            return null;
        }

        var enrollments = await Connection.QueryAsync<ParticipantEnrollmentHistoryItem>(
            CreateCommand(SqlFragments.ParticipantEnrollmentHistory(), new { Id = id }));

        return detailRow.ToDto(enrollments);
    }

    public async Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken)
    {
        const string sql = """
UPDATE dbo.[Participant]
SET AdminNote = @Note,
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = @Id;
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var affected = await Connection.ExecuteAsync(CreateCommand(sql, new { Id = id, Note = note }));
        return affected > 0;
    }
}
