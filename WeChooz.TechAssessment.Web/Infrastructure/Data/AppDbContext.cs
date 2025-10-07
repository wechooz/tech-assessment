using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Participant> Participants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.ShortDescription).IsRequired().HasMaxLength(500);
            entity.Property(c => c.LongDescriptionMarkdown).IsRequired();
            entity.Property(c => c.DurationDays).IsRequired();
            entity.Property(c => c.TargetAudience).HasConversion<string>();
            entity.Property(c => c.MaxCapacity).IsRequired();
            entity.HasOne(c => c.Trainer)
                  .WithMany(t => t.Courses)
                  .HasForeignKey(c => c.TrainerId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable("Courses");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.StartDate).IsRequired();
            entity.Property(s => s.Mode).HasConversion<string>();
            entity.HasOne(s => s.Course)
                  .WithMany(c => c.Sessions)
                  .HasForeignKey(s => s.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(s => s.Participants)
                  .WithMany(p => p.Sessions)
                  .UsingEntity(j => j.ToTable("SessionParticipants"));

            entity.ToTable("Sessions");
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(t => t.LastName).IsRequired().HasMaxLength(100);
            entity.ToTable("Trainers");
        });

        modelBuilder.Entity<Participant>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(p => p.LastName).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Email).IsRequired().HasMaxLength(255);
            entity.Property(p => p.CompanyName).IsRequired().HasMaxLength(200);
            entity.ToTable("Participants");
        });
    }
}
