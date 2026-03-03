using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WeChooz.TechAssessment.Infrastructure.Persistence;

/// <summary>
/// Used by EF Core tools at design time (e.g. migrations) to create <see cref="FormationDbContext"/>.
/// Set environment variable Formation__ConnectionString to override; otherwise uses default for local Docker SQL Server.
/// </summary>
public sealed class FormationDbContextFactory : IDesignTimeDbContextFactory<FormationDbContext>
{
    private const string DefaultConnectionString =
        "Server=localhost,5678;Database=formation;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=True;";

    public FormationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("Formation__ConnectionString")
            ?? DefaultConnectionString;

        var optionsBuilder = new DbContextOptionsBuilder<FormationDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new FormationDbContext(optionsBuilder.Options);
    }
}
