extern alias WebProject;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WeChooz.TechAssessment.Infrastructure.Data;

namespace WeChooz.TechAssessment.Tests;

/// <summary>
/// In-process test server using an in-memory EF Core database and a
/// header-based auth scheme rather than cookies.
/// </summary>
public class ApiFactory : WebApplicationFactory<WebProject::Program>, IAsyncLifetime
{
    // Unique DB per factory instance → test-class isolation.
    private readonly string _dbName = $"TestDb_{Guid.NewGuid():N}";

    public ApiFactory()
    {
        // Must be set before WebApplication.CreateBuilder reads configuration.
        // ASP.NET Core maps ConnectionStrings__key → ConnectionStrings:key.
        Environment.SetEnvironmentVariable("ConnectionStrings__formation", "placeholder");
        Environment.SetEnvironmentVariable("ConnectionStrings__cache", "placeholder");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test"); // prevents DbSeeder from running

        builder.ConfigureServices(services =>
        {
            // ── Replace SQL Server DbContext with in-memory ──────────────────
            // EF Core 10 registers provider options via IDbContextOptionsConfiguration<T>
            // (singleton callbacks). We must remove ALL of them, not just DbContextOptions<T>,
            // otherwise both SqlServer and InMemory end up in the same options and EF Core throws.
            var toRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<FormationDbContext>) ||
                    d.ServiceType == typeof(FormationDbContext) ||
                    (d.ServiceType.IsGenericType &&
                     d.ServiceType.GenericTypeArguments.Contains(typeof(FormationDbContext)) &&
                     d.ServiceType.FullName?.Contains("DbContextOptionsConfiguration") == true))
                .ToList();

            foreach (var d in toRemove) services.Remove(d);

            services.AddDbContext<FormationDbContext>(opt =>
                opt.UseInMemoryDatabase(_dbName));

            // ── Override authentication with header-based test scheme ─────────
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                opt.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                opt.DefaultForbidScheme = TestAuthHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.SchemeName, _ => { });
        });
    }

    /// <summary>Creates an authenticated HTTP client for the given role.</summary>
    public HttpClient CreateClientAs(string role)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.Header, role);
        return client;
    }

    /// <summary>Creates an unauthenticated HTTP client.</summary>
    public new HttpClient CreateClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    public async Task InitializeAsync()
    {
        // Trigger EnsureCreated (called inside Program startup) by warming the server.
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<FormationDbContext>()
            .Database.EnsureCreatedAsync();
    }

    public new Task DisposeAsync() => base.DisposeAsync().AsTask();
}
