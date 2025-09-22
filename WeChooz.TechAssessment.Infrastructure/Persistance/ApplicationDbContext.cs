using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Infrastructure.Persistance;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Participant> Participants { get; set; }
    public DbSet<SessionParticipant> SessionParticipants { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ShortDescription).IsRequired().HasMaxLength(500);
            entity.Property(e => e.LongDescriptionMarkdown).IsRequired();
            entity.Property(e => e.TargetAudience).IsRequired().HasMaxLength(200);
            entity.Property(e => e.TrainerFirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TrainerLastName).IsRequired().HasMaxLength(100);
        });
        builder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DeliveryMode).IsRequired().HasMaxLength(50);
            entity.HasOne(e => e.Course)
                .WithMany(c => c.Sessions)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Participants)
                .WithMany(p => p.Sessions)
                .UsingEntity<SessionParticipant>(
                    j => j.HasOne(sp => sp.Participant)
                        .WithMany(p => p.SessionParticipants)
                        .HasForeignKey(sp => sp.ParticipantId),
                    j => j.HasOne(sp => sp.Session)
                        .WithMany(s => s.SessionParticipants)
                        .HasForeignKey(sp => sp.SessionId),
                    j =>
                    {
                        j.HasKey(sp => sp.Id);
                        j.Property(sp => sp.Status).HasMaxLength(50).HasDefaultValue("Enrolled");
                        j.HasIndex(sp => new { sp.SessionId, sp.ParticipantId }).IsUnique();
                    });
        });
        builder.Entity<Participant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);

            entity.HasIndex(e => e.Email).IsUnique();
        });
        builder.Entity<SessionParticipant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);

            entity.HasIndex(e => new { e.SessionId, e.ParticipantId }).IsUnique();
        });
    }
}