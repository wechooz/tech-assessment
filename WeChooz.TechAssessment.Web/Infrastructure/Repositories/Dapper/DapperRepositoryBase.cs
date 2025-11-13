using System.Data;
using System.Data.Common;
using Dapper;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal abstract class DapperRepositoryBase(DbConnection connection)
{
    private readonly SemaphoreSlim _connectionSemaphore = new(1, 1);

    protected DbConnection Connection { get; } = connection;

    protected async Task EnsureConnectionOpenAsync(CancellationToken cancellationToken)
    {
        if (Connection.State == ConnectionState.Open)
            return;

        await _connectionSemaphore.WaitAsync();
        try
        {
            if (Connection.State != ConnectionState.Open)
                await Connection.OpenAsync(cancellationToken);
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    protected static CommandDefinition CreateCommand(string sql, object? parameters = null, DbTransaction? transaction = null)
        => new(sql, parameters, transaction);
}
