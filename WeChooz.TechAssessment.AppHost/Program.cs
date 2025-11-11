using WeChooz.TechAssessment.AppHost.Infrastructure;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServerPassword = builder.AddParameter("sql-server-password", true);
var sqlServer = builder.AddSqlServer("sql-server", sqlServerPassword, 5678)
                        .WithContainerName("sql_server")
                        .WithLifetime(ContainerLifetime.Persistent)
                        .WithEndpoint("tcp", endpoint => endpoint.IsProxied = false);
var sqlProjectMetadata = new Projects.WeChooz_TechAssessment_Database_SqlServer();
var formationScriptPath = Path.Combine(Path.GetDirectoryName(sqlProjectMetadata.ProjectPath)!, "Scripts", "formation-bootstrap.sql");

// Database provisioning order for the evaluator:
// 1. Start the SQL Server container (port 5678) via Aspire.
// 2. Create the logical 'formation' database resource.
// 3. Publish the SSDT sqlproj (schema + PostDeployment) into that database.
// 4. Re-run the historical bootstrap script to keep the seeded dataset identical.
var formationDb = sqlServer.AddDatabase("formation")
    .WithSqlProjectDeployment(sqlProjectMetadata.ProjectPath)
    .WithBootstrapScript(formationScriptPath);

var cache = builder.AddRedis("cache")
                    .WithContainerName("redis_cache")
                    .WithLifetime(ContainerLifetime.Persistent)
                    .WithRedisInsight(options => options
                        .WithContainerName("redis_insight")
                        .WithLifetime(ContainerLifetime.Persistent)
                    );

builder.AddProject<Projects.WeChooz_TechAssessment_Web>("webfrontend")
    .AddNpmRestore()
    .WithExternalHttpEndpoints()
    .WithReference(cache).WaitFor(cache)
    .WithReference(formationDb).WaitFor(formationDb);

builder.Build().Run();
