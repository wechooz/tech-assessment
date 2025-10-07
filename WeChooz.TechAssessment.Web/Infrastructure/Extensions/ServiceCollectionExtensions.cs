using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Application.Services;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Infrastructure.Data;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;

namespace WeChooz.TechAssessment.Web.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ITrainerRepository, TrainerRepository>();
        services.AddScoped<IParticipantRepository, ParticipantRepository>();

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IParticipantService, ParticipantService>();

        return services;
    }
}
