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

internal sealed class DapperTrainerRepository : DapperRepositoryBase, ITrainerRepository
{
    public DapperTrainerRepository(DbConnection connection)
        : base(connection)
    {
    }

    public async Task<IReadOnlyList<TrainerAdminListItem>> ListAsync(CancellationToken cancellationToken)
    {
        const string sql = """
SELECT Id, FirstName, LastName, Email
FROM dbo.[Trainer]
ORDER BY LastName, FirstName;
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var items = await Connection.QueryAsync<TrainerAdminListItem>(CreateCommand(sql));
        return items.ToList();
    }

    public async Task<TrainerAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        await EnsureConnectionOpenAsync(cancellationToken);
        var sql = SqlFragments.TrainerDetail();
        return await Connection.QuerySingleOrDefaultAsync<TrainerAdminDetail>(CreateCommand(sql, new { Id = id }));
    }

    public async Task<TrainerAdminDetail> CreateAsync(TrainerWriteModel trainer, CancellationToken cancellationToken)
    {
        const string insertSql = """
INSERT INTO dbo.[Trainer] (FirstName, LastName, Email)
VALUES (@FirstName, @LastName, @Email);
SELECT CAST(SCOPE_IDENTITY() AS int);
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var newId = await Connection.ExecuteScalarAsync<int>(CreateCommand(insertSql, new
        {
            trainer.FirstName,
            trainer.LastName,
            trainer.Email
        }));

        var created = await GetDetailAsync(newId, cancellationToken);
        return created ?? throw new InvalidOperationException("Unable to load created trainer.");
    }

    public async Task<TrainerAdminDetail?> UpdateAsync(int id, TrainerWriteModel trainer, CancellationToken cancellationToken)
    {
        const string updateSql = """
UPDATE dbo.[Trainer]
SET FirstName = @FirstName,
    LastName = @LastName,
    Email = @Email
WHERE Id = @Id;
""";

        await EnsureConnectionOpenAsync(cancellationToken);
        var affected = await Connection.ExecuteAsync(CreateCommand(updateSql, new
        {
            Id = id,
            trainer.FirstName,
            trainer.LastName,
            trainer.Email
        }));

        if (affected == 0)
        {
            return null;
        }

        return await GetDetailAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string deleteSql = "DELETE FROM dbo.[Trainer] WHERE Id = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var affected = await Connection.ExecuteAsync(CreateCommand(deleteSql, new { Id = id }));
        return affected > 0;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludedId, CancellationToken cancellationToken)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Email = @Email AND (@ExcludedId IS NULL OR Id <> @ExcludedId);";

        await EnsureConnectionOpenAsync(cancellationToken);
        var count = await Connection.ExecuteScalarAsync<int>(CreateCommand(sql, new { Email = email, ExcludedId = excludedId }));
        return count > 0;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.[Trainer] WHERE Id = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var count = await Connection.ExecuteScalarAsync<int>(CreateCommand(sql, new { Id = id }));
        return count > 0;
    }

    public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.[Session] WHERE TrainerId = @Id;";

        await EnsureConnectionOpenAsync(cancellationToken);
        var count = await Connection.ExecuteScalarAsync<int>(CreateCommand(sql, new { Id = id }));
        return count > 0;
    }
}
