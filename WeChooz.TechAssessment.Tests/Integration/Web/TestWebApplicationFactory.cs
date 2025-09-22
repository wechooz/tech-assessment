using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Infrastructure.Persistance;
using Microsoft.Extensions.Configuration;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Repositories;
using Microsoft.Extensions.Hosting;
namespace WeChooz.TechAssessment.Tests.Integration.Web;
public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                {"ConnectionStrings:formation", ""},
                {"ConnectionStrings:DefaultConnection", ""},
                {"ConnectionStrings:cache", ""}
            });
        });
        builder.ConfigureServices(services =>
        {

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(databaseName: "TestDatabase");
            });

            var authorizationService = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(IAuthorizationService));
            if (authorizationService != null)
            {
                services.Remove(authorizationService);
            }

            services.AddSingleton<IAuthorizationService, TestAuthorizationService>();
        });
        builder.UseEnvironment("Testing");
    }
}
public class TestAuthorizationService : IAuthorizationService
{
    public Task<AuthorizationResult> AuthorizeAsync(System.Security.Claims.ClaimsPrincipal user, object? resource, IEnumerable<IAuthorizationRequirement> requirements)
    {
        return Task.FromResult(AuthorizationResult.Success());
    }
    public Task<AuthorizationResult> AuthorizeAsync(System.Security.Claims.ClaimsPrincipal user, object? resource, string policyName)
    {
        return Task.FromResult(AuthorizationResult.Success());
    }
}