using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.OpenApi.Models;
using Vite.AspNetCore;
using WeChooz.TechAssessment.Application;
using WeChooz.TechAssessment.Infrastructure;

namespace WeChooz.TechAssessment.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWeChoozServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {

        services.AddInfrastructure(configuration, environment);
        services.AddApplication();

        services.AddWeChoozCaching(configuration);

        services.AddWeChoozSecurity(configuration);

        services.AddWeChoozMvc();

        services.AddWeChoozCors(configuration, environment);

        services.AddWeChoozSwagger();

        services.AddWeChoozAuthorization();

        services.AddWeChoozVite();

        return services;
    }

    private static IServiceCollection AddWeChoozCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnectionString = configuration.GetConnectionString("cache")
            ?? throw new InvalidOperationException("Connection string 'cache' not found.");

        services.AddStackExchangeRedisCache(options => options.Configuration = redisConnectionString);
        services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(_ =>
            StackExchange.Redis.ConnectionMultiplexer.Connect(redisConnectionString));

        return services;
    }

    private static IServiceCollection AddWeChoozSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(365);
        });

        var requestLimits = configuration.GetSection("RequestLimits");
        var limits = new
        {
            MaxBodySizeMB = requestLimits.GetValue("MaxRequestBodySizeMB", 10),
            MaxHeadersSizeKB = requestLimits.GetValue("MaxRequestHeadersSizeKB", 32),
            MaxLineSizeKB = requestLimits.GetValue("MaxRequestLineSizeKB", 8),
            MaxHeaderCount = requestLimits.GetValue("MaxRequestHeaderCount", 100),
            MaxFormValueSizeKB = requestLimits.GetValue("MaxFormValueSizeKB", 4),
            MaxFormValueCount = requestLimits.GetValue("MaxFormValueCount", 1024),
            MaxFormKeySizeKB = requestLimits.GetValue("MaxFormKeySizeKB", 2)
        };

        services.Configure<IISServerOptions>(options =>
            options.MaxRequestBodySize = limits.MaxBodySizeMB * 1024 * 1024);

        services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = limits.MaxBodySizeMB * 1024 * 1024;
            options.Limits.MaxRequestHeadersTotalSize = limits.MaxHeadersSizeKB * 1024;
            options.Limits.MaxRequestLineSize = limits.MaxLineSizeKB * 1024;
            options.Limits.MaxRequestHeaderCount = limits.MaxHeaderCount;
            options.AddServerHeader = false;
        });

        services.Configure<FormOptions>(options =>
        {
            options.ValueLengthLimit = limits.MaxFormValueSizeKB * 1024;
            options.ValueCountLimit = limits.MaxFormValueCount;
            options.KeyLengthLimit = limits.MaxFormKeySizeKB * 1024;
            options.MultipartHeadersLengthLimit = 16 * 1024;
            options.MultipartBodyLengthLimit = limits.MaxBodySizeMB * 1024 * 1024;
            options.MultipartBoundaryLengthLimit = 128;
        });

        return services;
    }

    private static IServiceCollection AddWeChoozMvc(this IServiceCollection services)
    {
        services.AddControllersWithViews();
        services.Configure<RazorViewEngineOptions>(options =>
            options.ViewLocationFormats.Add("/{1}/_Views/{0}" + RazorViewEngine.ViewExtension));

        return services;
    }

    private static IServiceCollection AddWeChoozCors(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddCors(options =>
        {
            if (environment.IsDevelopment())
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://localhost:5180", "https://localhost:5180", "https://localhost:7229")
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials();
                });
            }
            else
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                                   ?? new[] { "https://yourdomain.com" };
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                          .WithHeaders("Content-Type", "Authorization", "X-Requested-With")
                          .AllowCredentials()
                          .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
                });
            }
        });

        return services;
    }

    private static IServiceCollection AddWeChoozSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WeChooz Training Management API",
                Version = "v1",
                Description = "API for managing training courses, sessions, and participants"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

        return services;
    }

    private static IServiceCollection AddWeChoozAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            var defaultPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            options.AddPolicy("Formation", policy => policy.Combine(defaultPolicy).RequireRole("formation"));
            options.AddPolicy("Sales", policy => policy.Combine(defaultPolicy).RequireRole("sales"));
        });

        return services;
    }

    private static IServiceCollection AddWeChoozVite(this IServiceCollection services)
    {
        services.AddViteServices(options =>
        {
            options.Server.Port = 5180;
            options.Server.Https = true;
            options.Server.AutoRun = false;
            options.Server.UseReactRefresh = true;
            options.Manifest = "vite.manifest.json";
        });

        return services;
    }
}