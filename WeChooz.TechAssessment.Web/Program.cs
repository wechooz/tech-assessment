using System.Data.Common;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Vite.AspNetCore;
using WeChooz.TechAssessment.ServiceDefaults.Health;
using WeChooz.TechAssessment.Web.Admin;
using WeChooz.TechAssessment.Web.Endpoints;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Errors;
using WeChooz.TechAssessment.Web.Infrastructure.Options;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Dapper;
using WeChooz.TechAssessment.Web.Public;
using WeChooz.TechAssessment.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults(); // already configures OTel + default health checks

var databaseConnectionString = builder.Configuration.GetConnectionString("Default")
    ?? builder.Configuration["ConnectionStrings:Default"]
    ?? builder.Configuration.GetConnectionString("formation")
    ?? builder.Configuration["ConnectionStrings:formation"]
    ?? throw new InvalidOperationException("Missing connection string 'Default' or 'formation'.");

var redisConnectionString = builder.Configuration["Redis:ConnectionString"]
    ?? builder.Configuration.GetConnectionString("cache")
    ?? builder.Configuration["ConnectionStrings:cache"]
    ?? throw new InvalidOperationException("Missing configuration value 'Redis:ConnectionString' or connection string 'cache'.");

builder.Services.Configure<DatabaseOptions>(options => options.ConnectionString = databaseConnectionString);
builder.Services.Configure<RedisOptions>(options => options.ConnectionString = redisConnectionString);

builder.Services.AddHealthChecks() // on COMPLÈTE les checks existants
    .AddSqlServer(databaseConnectionString, name: "sql", tags: new[] { HealthTags.Ready })     // readiness SQL
    .AddRedis(redisConnectionString, name: "redis", tags: new[] { HealthTags.Ready });    // readiness Redis

var defaultCulture = new CultureInfo("fr-FR");
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

var requestLocalizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(defaultCulture.Name)
    .AddSupportedCultures(defaultCulture.Name)
    .AddSupportedUICultures(defaultCulture.Name);

builder.Services.AddControllersWithViews();
builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Add("/{1}/_Views/{0}" + RazorViewEngine.ViewExtension);
});
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Cookie.Name = "wchz.auth";
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments(RoutePrefixes.ApiRoot, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                if (context.Request.Path.StartsWithSegments(RoutePrefixes.ApiRoot, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization(options =>
{
    var defaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("Formation", policy => policy.Combine(defaultPolicy).RequireRole(Roles.Formation));
    options.AddPolicy("Sales", policy => policy.Combine(defaultPolicy).RequireRole(Roles.Sales));
    options.AddPolicy("Participants", policy => policy.Combine(defaultPolicy).RequireRole(Roles.Formation, Roles.Sales));
});

builder.Services.AddScoped<DbConnection>(sp =>
{
    var databaseOptions = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;
    return new SqlConnection(databaseOptions.ConnectionString);
});
builder.Services.AddScoped<IParticipantAdminService, ParticipantAdminService>();
builder.Services.AddScoped<ICourseRepository, DapperCourseRepository>();
builder.Services.AddScoped<ITrainerRepository, DapperTrainerRepository>();
builder.Services.AddScoped<ISessionRepository, DapperSessionRepository>();
builder.Services.AddScoped<IParticipantRepository, DapperParticipantRepository>();
builder.Services.AddScoped<IEnrollmentRepository, DapperEnrollmentRepository>();

builder.Services.AddViteServices(options =>
{
    options.Server.Port = 5180;
    options.Server.Https = true;
    options.Server.AutoRun = true;
    options.Server.UseReactRefresh = true;
    options.Manifest = "vite.manifest.json";
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var problem = ErrorMapper.ToProblemDetails(feature?.Error);
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(problem);
    });
});

app.UseRequestLocalization(requestLocalizationOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
        name: "fallback_admin",
        pattern: "admin/{*subpath}",
        constraints: new { subpath = @"^(?!swagger).*$" },
        defaults: new { controller = "Admin", action = "Handle" }
);
app.MapControllerRoute(
        name: "fallback_admin_root",
        pattern: "admin/",
        defaults: new { controller = "Admin", action = "Handle" }
    );
app.MapControllerRoute(
        name: "fallback_home",
        pattern: "{*subpath}",
        constraints: new { subpath = @"^(?!swagger).*$" },
        defaults: new { controller = "Home", action = "Handle" }
);
app.MapControllerRoute(
        name: "fallback_home_root",
        pattern: "",
        defaults: new { controller = "Home", action = "Handle" }
    );

if (app.Environment.IsDevelopment())
{
    app.UseWebSockets();
    app.UseViteDevelopmentServer(true);
}

app.MapPublicEnrollmentEndpoints();
app.MapPublicSessionsEndpoints();
app.UseMiddleware<AdminCsrfMiddleware>();
app.MapAdminEndpoints();

app.MapDefaultEndpoints();          // /health + /alive (en DEV uniquement)

app.Run();

public partial class Program;
