using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Infrastructure.Data;
using WeChooz.TechAssessment.Infrastructure.Repositories;

namespace WeChooz.TechAssessment.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<FormationDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly(typeof(FormationDbContext).Assembly.FullName)));

        services.AddScoped<ICoursRepository, CoursRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IParticipantRepository, ParticipantRepository>();

        return services;
    }
}
