using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Dapper;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;

internal abstract class DapperRepositoryBase
{
    private readonly SemaphoreSlim _connectionSemaphore = new(1, 1);

    protected DapperRepositoryBase(DbConnection connection)
    {
        Connection = connection;
    }

    protected DbConnection Connection { get; }

    protected async Task EnsureConnectionOpenAsync(CancellationToken cancellationToken)
    {
        if (Connection.State == ConnectionState.Open)
        {
            return;
        }

        await _connectionSemaphore.WaitAsync();
        try
        {
            if (Connection.State != ConnectionState.Open)
            {
                await Connection.OpenAsync();
            }
        }
        finally
        {
            _connectionSemaphore.Release();
        }
    }

    protected static CommandDefinition CreateCommand(string sql, object? parameters = null, DbTransaction? transaction = null)
        => new(sql, parameters, transaction);
}
