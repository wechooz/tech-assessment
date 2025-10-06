using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<Participant> Participants => Set<Participant>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasOne(e => e.Trainer)
                    .WithMany(t => t.Courses)
                    .IsRequired();

                entity.HasMany(e => e.Sessions)
                    .WithOne(s => s.Course)
                    .HasForeignKey(s => s.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Session>(entity =>
            {
                entity.HasMany(e => e.Participants)
                    .WithMany(p => p.Sessions);
            });
        }
    }
}
