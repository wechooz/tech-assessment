using System.Text;
using Microsoft.Data.SqlClient;

namespace WeChooz.TechAssessment.AppHost.Infrastructure;

internal static class SqlServerDatabaseResourceExtensions
{
    public static IResourceBuilder<SqlServerDatabaseResource> WithBootstrapScript(
        this IResourceBuilder<SqlServerDatabaseResource> builder,
        string scriptPath)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(scriptPath);

        if (!File.Exists(scriptPath))
            throw new FileNotFoundException("Bootstrap script not found.", scriptPath);

        var scriptContent = File.ReadAllText(scriptPath);
        return DistributedApplicationEventingExtensions.OnResourceReady(builder,
            async (resource, @event, ct) =>
            {
                var connectionString = await resource.ConnectionStringExpression
                    .GetValueAsync(ct)
                    .ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new DistributedApplicationException(
                        $"Connection string for database '{resource.Name}' is not available.");

                await ExecuteBatchesAsync(connectionString, scriptContent, ct).ConfigureAwait(false);
            });
    }

    private static async Task ExecuteBatchesAsync(string connectionString, string script, CancellationToken ct)
    {
        await using var connection = await OpenConnectionWithRetryAsync(connectionString, ct).ConfigureAwait(false);

        foreach (var batch in SplitSqlBatches(script))
        {
            if (string.IsNullOrWhiteSpace(batch))
                continue;

            await using var command = new SqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync(ct);
        }
    }

    private static IEnumerable<string> SplitSqlBatches(string script)
    {
        using var reader = new StringReader(script);
        var builder = new StringBuilder();

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
            {
                yield return builder.ToString();
                builder.Clear();
            }
            else
            {
                builder.AppendLine(line);
            }
        }

        if (builder.Length > 0)
            yield return builder.ToString();
    }

    private static async Task<SqlConnection> OpenConnectionWithRetryAsync(string connectionString, CancellationToken ct)
    {
        const int maxAttempts = 10;
        var delay = TimeSpan.FromSeconds(1);

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var connection = new SqlConnection(connectionString);
            try
            {
                await connection.OpenAsync(ct).ConfigureAwait(false);
                return connection;
            }
            catch (SqlException ex) when (IsTransient(ex) && attempt < maxAttempts - 1)
            {
                await connection.DisposeAsync().ConfigureAwait(false);
                await Task.Delay(delay, ct).ConfigureAwait(false);
            }
        }

        var finalConnection = new SqlConnection(connectionString);
        await finalConnection.OpenAsync(ct).ConfigureAwait(false);
        return finalConnection;
    }

    private static bool IsTransient(SqlException ex)
    {
        // 4060: Cannot open database requested by the login
        // 18456: Login failed for user
        // 233 / 64: Connection initialization issues while SQL Server is still starting
        // -2: Timeout expired
        return ex.Number is 4060 or 18456 or 233 or 64 or -2;
    }
}
