using WeChooz.TechAssessment.AppHost.Infrastructure;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServerPassword = builder.AddParameter("sql-server-password", true);
var sqlServer = builder.AddSqlServer("sql-server", sqlServerPassword, 5678)
                        .WithContainerName("sql_server")
                        .WithLifetime(ContainerLifetime.Persistent)
                        .WithEndpoint("tcp", endpoint => endpoint.IsProxied = false);
var sqlProjectMetadata = new Projects.WeChooz_TechAssessment_Database_SqlServer();
var formationScriptPath = Path.Combine(Path.GetDirectoryName(sqlProjectMetadata.ProjectPath)!, "Scripts", "formation-bootstrap.sql");

// Ordre de provisionnement de la base pour l'évaluateur :
// 1. Démarrer le conteneur SQL Server (port 5678) via Aspire.
// 2. Créer la ressource logique de base de données « formation ».
// 3. Publier le projet SSDT (schéma + PostDeployment) dans cette base.
// 4. Relancer le script bootstrap historique pour conserver un jeu de données identique.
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
