using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;
using WeChooz.TechAssessment.Infrastructure.Repositories;
using WeChooz.TechAssessment.Infrastructure.Services;

namespace WeChooz.TechAssessment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment? environment = null)
    {
        var isTestEnvironment = environment?.EnvironmentName == "Testing";

        if (!isTestEnvironment)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("formation")));

            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/admin/login";
                options.AccessDeniedPath = "/admin/access-denied";
            });
        }

        services.AddScoped<ICourseRepository, CourseRepository>()
                .AddScoped<ISessionRepository, SessionRepository>()
                .AddScoped<IParticipantRepository, ParticipantRepository>()
                .AddScoped<ISessionParticipantRepository, SessionParticipantRepository>()
                .AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IHtmlSanitizerService, HtmlSanitizerService>()
                .AddSingleton<ISqlInjectionProtectionService, SqlInjectionProtectionService>()
                .AddSingleton<ICacheService, RedisCacheService>()
                .AddSingleton<ICacheInvalidationService, CacheInvalidationService>();

        return services;
    }
}