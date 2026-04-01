using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Infrastructure.Data;

public class FormationDbContext : DbContext
{
    public FormationDbContext(DbContextOptions<FormationDbContext> options) : base(options)
    {
    }

    public DbSet<Cours> Cours => Set<Cours>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Participant> Participants => Set<Participant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FormationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
