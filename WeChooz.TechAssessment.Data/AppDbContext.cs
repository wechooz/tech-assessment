using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Data.Entities;
using WeChooz.TechAssessment.Data.Enums;

namespace WeChooz.TechAssessment.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            SeedData(modelBuilder);
        }

        public DbSet<Cours> Courses { get; set; }
        public DbSet<Formateur> Formateurs { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Participant> Participants { get; set; }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var formateur = new Formateur { Id = 1, Nom = "Trainer", Prenom = "Test" };
            var participant = new Participant { Id = 1, Nom = "Attendee", Prenom = "Test", Email = "attendee.test@compagny.com", Entreprise = "Company"};
            var cours = new Cours { Id = 1, Nom = "Cours de test", Chapo = "Petit cours de test", Description = "Description du cours de Test", Duree = 4, Cible = CibleEnum.Elu, Capacite = 10, FormateurId = 1};
            var session = new Session { Id = 1, CoursId = 1, Date = new DateTime (2026, 02, 24), Delivrance = DelivranceEnum.Presentiel};

            modelBuilder.Entity<Session>()
            .HasMany(s => s.Participants)
            .WithMany(p => p.Sessions)
            .UsingEntity<Dictionary<string, object>>(
                "ParticipantSession", // nom de la table de jointure (optionnel mais pratique)
                r => r.HasOne<Participant>().WithMany().HasForeignKey("ParticipantId"),
                l => l.HasOne<Session>().WithMany().HasForeignKey("SessionId"),
                rl =>
                {
                    rl.HasKey("ParticipantId", "SessionId");

                    // Seed de la jointure : (ParticipantId, SessionId)
                    rl.HasData(
                        new { ParticipantId = 1, SessionId = 1 }
                    );
                });


            modelBuilder.Entity<Formateur>().HasData(formateur);
            modelBuilder.Entity<Participant>().HasData(participant);
            modelBuilder.Entity<Cours>().HasData(cours);
            modelBuilder.Entity<Session>().HasData(session);

        }


    }
}
