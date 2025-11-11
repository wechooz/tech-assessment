using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Vite.AspNetCore;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.Mapping;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;
using WeChooz.TechAssessment.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

var sqlServerConnectionString = builder.Configuration.GetConnectionString("formation") ?? throw new InvalidOperationException("Connection string 'formation' not found.");
var redisConnectionString = builder.Configuration.GetConnectionString("cache") ?? throw new InvalidOperationException("Connection string 'cache' not found.");

// Ajouter le logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug(); 
//builder.Logging.AddFilter("Logs/myapp-{Date}.log");

// Services and Repositories injection
builder.Services.Scan(scan => scan
    .FromAssemblyOf<TrainingContext>()
    .AddClasses(classes => classes.AssignableTo(typeof(ICommandRepository<>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime()
    .AddClasses(classes => classes.AssignableTo(typeof(IQueryRepository<>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime()
);
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ICourseService, CourseService>();

// AutoMapper injection
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

builder.Services.AddControllers();

// API documentation
builder.Services.AddOpenApi();


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Add("/{1}/_Views/{0}" + RazorViewEngine.ViewExtension);
});
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Cookie.Name = "AspireAuthCookie";
    });

builder.Services
    .AddAuthentication("SimpleRoleAuth")
    .AddScheme<SimpleRoleAuthOptions, SimpleRoleAuthHandler>("SimpleRoleAuth", null);

builder.Services.AddAuthorization(options =>
{
    var defaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("Formation", policy => policy.Combine(defaultPolicy).RequireRole("formation"));
    options.AddPolicy("Sales", policy => policy.Combine(defaultPolicy).RequireRole("sales"));
});

builder.Services.AddViteServices(options =>
{
    options.Server.Port = 5180;
    options.Server.Https = true;
    options.Server.AutoRun = true;
    options.Server.UseReactRefresh = true;
    options.Manifest = "vite.manifest.json";
});

builder.Services.AddDbContext<TrainingContext>(options =>
    options.UseSqlServer(sqlServerConnectionString));

// Add swagger documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WeChooz Training Program",
        Version = "v1",
        Description = "API de gestion des formations WeChooz (cours, sessions, participants)."
    });
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles(); // Sert les bundles JS/CSS générés par Vite
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<TrainingContext>();
//    db.Database.Migrate();
//}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.UseRouting();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WeChooz API V1");
        c.RoutePrefix = "swagger";
    });
}

app.Run();
