using WeChooz.TechAssessment.Infrastructure.Persistance;
using WeChooz.TechAssessment.Web.Middleware;
using Microsoft.EntityFrameworkCore;

namespace WeChooz.TechAssessment.Web.Extensions;

public static class WebApplicationExtensions
{
    public static async Task<WebApplication> ConfigureWeChoozPipelineAsync(this WebApplication app)
    {

        await app.InitializeDatabaseAsync();

        app.UseMiddleware<GlobalExceptionMiddleware>();

        app.ConfigureDevelopmentMiddleware();

        app.ConfigureProductionMiddleware();

        app.ConfigureCommonMiddleware();

        app.ConfigureRouting();

        return app;
    }

    private static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (context.Database.GetPendingMigrations().Any())
        {
            await context.Database.MigrateAsync();
        }

        var seedDataPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "WeChooz.TechAssessment.Database.SqlServer", "Scripts", "Post-Deployment", "SeedData.sql");
        if (File.Exists(seedDataPath))
        {
            var seedSql = await File.ReadAllTextAsync(seedDataPath);
            if (!string.IsNullOrEmpty(seedSql))
            {
                await context.Database.ExecuteSqlRawAsync(seedSql);
            }
        }
    }

    private static WebApplication ConfigureDevelopmentMiddleware(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "WeChooz Training Management API v1");
                c.RoutePrefix = "swagger";
                c.DocumentTitle = "WeChooz Training Management API";
            });
        }

        return app;
    }

    private static WebApplication ConfigureProductionMiddleware(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        return app;
    }

    private static WebApplication ConfigureCommonMiddleware(this WebApplication app)
    {
        app.UseHttpsRedirection();
        app.UseCors("AllowFrontend");
        app.UseAntiforgery();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    private static WebApplication ConfigureRouting(this WebApplication app)
    {
        app.MapDefaultEndpoints();
        app.MapControllers();

        app.MapControllerRoute(
            name: "admin",
            pattern: "admin/{*subpath}",
            defaults: new { controller = "Admin", action = "Handle" }
        );

        app.MapControllerRoute(
            name: "home",
            pattern: "{*subpath}",
            constraints: new { subpath = @"^(?!api|swagger).*$" },
            defaults: new { controller = "Home", action = "Handle" }
        );

        app.MapControllerRoute(
            name: "root",
            pattern: "",
            defaults: new { controller = "Home", action = "Handle" }
        );

        return app;
    }
}