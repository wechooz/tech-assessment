using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Infrastructure.Persistence;

public sealed class FormationDbContext : DbContext, IUnitOfWork
{
    public FormationDbContext(DbContextOptions<FormationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Participant> Participants => Set<Participant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.ShortDescription).HasMaxLength(1024);
            entity.Property(e => e.LongDescription).HasColumnType("nvarchar(max)");
            entity.Property(e => e.TrainerFirstName).HasMaxLength(128);
            entity.Property(e => e.TrainerLastName).HasMaxLength(128);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("Sessions");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Course)
                .WithMany()
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Participants)
                .WithOne(p => p.Session)
                .HasForeignKey(p => p.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Participant>(entity =>
        {
            entity.ToTable("Participants");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LastName).HasMaxLength(128);
            entity.Property(e => e.FirstName).HasMaxLength(128);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.CompanyName).HasMaxLength(256);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        base.SaveChangesAsync(cancellationToken);
}
