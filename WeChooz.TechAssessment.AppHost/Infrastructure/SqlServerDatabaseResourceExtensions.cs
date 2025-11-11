using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Dac;

namespace WeChooz.TechAssessment.AppHost.Infrastructure;

internal static class SqlServerDatabaseResourceExtensions
{
    private static readonly ConditionalWeakTable<SqlServerDatabaseResource, TaskCompletionSource<bool>> SqlProjectDeploymentSignals = new();

    public static IResourceBuilder<SqlServerDatabaseResource> WithSqlProjectDeployment(
        this IResourceBuilder<SqlServerDatabaseResource> builder,
        string sqlProjectPath,
        Action<SqlProjectDeploymentOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(sqlProjectPath);

        var options = new SqlProjectDeploymentOptions(sqlProjectPath);
        configure?.Invoke(options);
        ApplyPublishProfileDefaults(options);
        var signal = EnsureDeploymentSignal(builder.Resource);

        return DistributedApplicationEventingExtensions.OnResourceReady(builder,
            async (resource, @event, ct) =>
            {
                try
                {
                    var connectionString = await resource.ConnectionStringExpression
                        .GetValueAsync(ct)
                        .ConfigureAwait(false);

                    if (string.IsNullOrWhiteSpace(connectionString))
                        throw new DistributedApplicationException(
                            $"Connection string for database '{resource.Name}' is not available.");

                    await BuildAndPublishSqlProjectAsync(connectionString, options, ct).ConfigureAwait(false);
                    signal.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    signal.TrySetException(ex);
                    throw;
                }
            });
    }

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
                await WaitForSqlProjectDeploymentAsync(resource, ct).ConfigureAwait(false);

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

    private static TaskCompletionSource<bool> EnsureDeploymentSignal(SqlServerDatabaseResource resource) =>
        SqlProjectDeploymentSignals.GetValue(resource, static _ => new(TaskCreationOptions.RunContinuationsAsynchronously));

    private static async Task WaitForSqlProjectDeploymentAsync(SqlServerDatabaseResource resource, CancellationToken ct)
    {
        if (SqlProjectDeploymentSignals.TryGetValue(resource, out var signal))
            await signal.Task.WaitAsync(ct).ConfigureAwait(false);
    }

    private static async Task BuildAndPublishSqlProjectAsync(
        string connectionString,
        SqlProjectDeploymentOptions options,
        CancellationToken ct)
    {
        var dacpacPath = await EnsureDacpacAsync(options, ct).ConfigureAwait(false);
        await PublishDacpacAsync(dacpacPath, connectionString, options, ct).ConfigureAwait(false);
    }

    private static async Task<string> EnsureDacpacAsync(SqlProjectDeploymentOptions options, CancellationToken ct)
    {
        var dacpacPath = options.GetDacpacPath();
        if (options.ForceRebuildDacpac || !File.Exists(dacpacPath))
            await BuildSqlProjectAsync(options, ct).ConfigureAwait(false);

        if (!File.Exists(dacpacPath))
            throw new FileNotFoundException($"Could not locate the dacpac for '{options.ProjectName}'.", dacpacPath);

        return dacpacPath;
    }

    private static async Task BuildSqlProjectAsync(SqlProjectDeploymentOptions options, CancellationToken ct)
    {
        var projectDirectory = options.ProjectDirectory;
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = projectDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        startInfo.ArgumentList.Add("build");
        startInfo.ArgumentList.Add(options.SqlProjectPath);
        startInfo.ArgumentList.Add("-c");
        startInfo.ArgumentList.Add(options.BuildConfiguration);

        Console.WriteLine($"[sqlproj] Building '{options.ProjectName}' ({options.BuildConfiguration})...");

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start dotnet to build the SQL project.");

        try
        {
            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync(ct).ConfigureAwait(false);

            var stdout = await stdoutTask.ConfigureAwait(false);
            var stderr = await stderrTask.ConfigureAwait(false);

            if (process.ExitCode != 0)
                throw new DistributedApplicationException(
                    $"Building SQL project '{options.ProjectName}' failed with exit code {process.ExitCode}.{Environment.NewLine}{stderr}{Environment.NewLine}{stdout}");
        }
        catch
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(true);
            }
            catch
            {
                // ignored
            }

            throw;
        }
    }

    private static async Task PublishDacpacAsync(
        string dacpacPath,
        string connectionString,
        SqlProjectDeploymentOptions options,
        CancellationToken ct)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
        {
            builder.InitialCatalog = options.TargetDatabaseName ??
                throw new DistributedApplicationException("The SQL project deployment needs a target database name.");
            connectionString = builder.ConnectionString;
        }

        var databaseName = builder.InitialCatalog;
        Console.WriteLine($"[sqlproj] Publishing '{options.ProjectName}' to database '{databaseName}'...");

        var deployOptions = new DacDeployOptions
        {
            BlockOnPossibleDataLoss = options.BlockOnPossibleDataLoss ?? false,
            DropObjectsNotInSource = options.DropObjectsNotInSource ?? false,
            IncludeCompositeObjects = options.IncludeCompositeObjects ?? true,
            CreateNewDatabase = false,
            DeployDatabaseInSingleUserMode = false,
            GenerateSmartDefaults = true
        };

        await Task.Run(() =>
        {
            using var package = DacPackage.Load(dacpacPath, DacSchemaModelStorageType.Memory);
            var dacServices = new DacServices(connectionString);
            dacServices.Deploy(package, databaseName, true, deployOptions);
        }, ct).ConfigureAwait(false);
    }

    private static void ApplyPublishProfileDefaults(SqlProjectDeploymentOptions options)
    {
        if (!options.UsePublishProfileDefaults)
            return;

        var publishProfilePath = options.PublishProfilePath;
        if (string.IsNullOrWhiteSpace(publishProfilePath) || !File.Exists(publishProfilePath))
            return;

        try
        {
            var profile = XDocument.Load(publishProfilePath);
            var ns = profile.Root?.Name.Namespace ?? XNamespace.None;
            var propertyGroup = profile.Root?.Element(ns + "PropertyGroup");
            if (propertyGroup is null)
                return;

            options.BlockOnPossibleDataLoss ??=
                ParseNullableBool(propertyGroup.Element(ns + "BlockOnPossibleDataLoss")?.Value);
            options.DropObjectsNotInSource ??=
                ParseNullableBool(propertyGroup.Element(ns + "DropObjectsNotInSource")?.Value);
            options.IncludeCompositeObjects ??=
                ParseNullableBool(propertyGroup.Element(ns + "IncludeCompositeObjects")?.Value);
            options.TargetDatabaseName ??=
                propertyGroup.Element(ns + "TargetDatabaseName")?.Value?.Trim();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[sqlproj] Unable to read publish profile '{publishProfilePath}': {ex.Message}");
        }
    }

    private static bool? ParseNullableBool(string? value)
    {
        if (bool.TryParse(value, out var result))
            return result;
        return null;
    }
}

internal sealed class SqlProjectDeploymentOptions
{
    private static readonly string DefaultConfiguration =
        Environment.GetEnvironmentVariable("DOTNET_CONFIGURATION") ?? "Debug";

    public SqlProjectDeploymentOptions(string sqlProjectPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(sqlProjectPath);

        SqlProjectPath = sqlProjectPath;
        ProjectDirectory = Path.GetDirectoryName(sqlProjectPath)
            ?? throw new InvalidOperationException("The SQL project directory could not be resolved.");
        ProjectName = Path.GetFileNameWithoutExtension(sqlProjectPath);

        var defaultProfile = Path.Combine(ProjectDirectory, "PublishProfiles", "AspireLocal.publish.xml");
        if (File.Exists(defaultProfile))
            PublishProfilePath = defaultProfile;
    }

    public string BuildConfiguration { get; set; } = DefaultConfiguration;
    public bool ForceRebuildDacpac { get; set; }
    public string? PublishProfilePath { get; set; }
    public bool UsePublishProfileDefaults { get; set; } = true;
    public bool? BlockOnPossibleDataLoss { get; set; }
    public bool? DropObjectsNotInSource { get; set; }
    public bool? IncludeCompositeObjects { get; set; }
    public string? TargetDatabaseName { get; set; }

    internal string SqlProjectPath { get; }
    internal string ProjectDirectory { get; }
    internal string ProjectName { get; }

    internal string GetDacpacPath()
    {
        var configurationDirectory = Path.Combine(ProjectDirectory, "bin", BuildConfiguration);
        var defaultPath = Path.Combine(configurationDirectory, $"{ProjectName}.dacpac");
        if (File.Exists(defaultPath))
            return defaultPath;

        if (Directory.Exists(configurationDirectory))
        {
            string? newest = null;
            DateTime latestWrite = DateTime.MinValue;

            foreach (var candidate in Directory.EnumerateFiles(configurationDirectory, $"{ProjectName}.dacpac", SearchOption.AllDirectories))
            {
                var writeTime = File.GetLastWriteTimeUtc(candidate);
                if (writeTime > latestWrite)
                {
                    latestWrite = writeTime;
                    newest = candidate;
                }
            }

            if (!string.IsNullOrEmpty(newest))
                return newest;
        }

        return defaultPath;
    }
}
