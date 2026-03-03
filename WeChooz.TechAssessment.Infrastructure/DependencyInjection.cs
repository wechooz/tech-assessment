using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Infrastructure.Persistence;
using WeChooz.TechAssessment.Infrastructure.Repositories;

namespace WeChooz.TechAssessment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<FormationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<FormationDbContext>());
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IParticipantRepository, ParticipantRepository>();

        return services;
    }
}
