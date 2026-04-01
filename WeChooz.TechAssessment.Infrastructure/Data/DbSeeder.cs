using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WeChooz.TechAssessment.Core.Domain.Entities;
using WeChooz.TechAssessment.Core.Domain.Enums;

namespace WeChooz.TechAssessment.Infrastructure.Data;

/// <summary>
/// Seeds demo data based on real WeChooz training content.
/// Only runs when the database is empty.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<FormationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<FormationDbContext>>();

        if (await db.Cours.AnyAsync()) return;

        logger.LogInformation("Seeding demo data...");

        // ── Cours ──────────────────────────────────────────────────────────────

        var cours5j = new Cours
        {
            Id = Guid.NewGuid(),
            Nom = "Formation élus CSE « tout-en-un » : Rôles, Fonctionnement CSE et SSCT — 5 jours",
            Chapo = "Maîtrisez vos attributions, droits et obligations d'élu CSE grâce à cette formation complète en 5 journées.",
            Description = """
## Objectifs

Cette formation permet à l'élu de maîtriser ses attributions, ses droits et obligations, ainsi que les outils nécessaires à l'exercice de son mandat.

Elle lui donne les clés pour :

- Organiser et animer le dialogue social
- Mener des consultations économiques et sociales
- Gérer les activités sociales et culturelles
- Renforcer son rôle en santé, sécurité et conditions de travail

## Programme

### Jour 1 : L'organisation et le fonctionnement du CSE
Composition, mise en place et fonctionnement du CSE. Rôle et missions des représentants du personnel. Heures de délégation, droits de circulation et affichage.

### Jour 2 : Les attributions consultatives et la BDESE
Procédures de consultation obligatoire, droit d'alerte économique et social. Présentation et utilisation de la Base de Données Économiques, Sociales et Environnementales (BDESE).

### Jour 3 : La prévention des risques et la mission SSCT
Principes généraux de prévention, document unique d'évaluation des risques (DUER). Rôle du CSE en matière de santé, sécurité et conditions de travail.

### Jour 4 : Les outils d'enquête et d'inspection du CSE
Méthodologie des enquêtes accident du travail, droit d'accès aux locaux et conduite des inspections des conditions de travail.

### Jour 5 : Les risques professionnels et le plan d'action
Évaluation des risques professionnels, construction d'un plan de prévention. Restitution des acquis et mise en situation.
""",
            Duree = 5,
            PopulationCible = PopulationCible.EluCSE,
            CapaciteMaximale = 12,
            FormateurNom = "Dupont",
            FormateurPrenom = "Marie",
        };

        var cours3j = new Cours
        {
            Id = Guid.NewGuid(),
            Nom = "Formation élus CSE « tout-en-un » : Rôles et Fonctionnement CSE — 3 jours",
            Chapo = "L'essentiel pour exercer votre mandat d'élu CSE, en format condensé de 3 journées.",
            Description = """
## Objectifs

Cette formation en 3 jours couvre les fondamentaux du rôle d'élu CSE :

- Distinguer les différentes attributions du CSE
- Connaître les droits et obligations des élus et de l'employeur
- Maîtriser les procédures de consultation et les outils à disposition du CSE
- Gérer les activités sociales et culturelles
- Renforcer le dialogue social et les actions en matière de santé et sécurité au travail

## Programme

### Jour 1 : Fonctionnement et attributions du CSE
Mise en place, composition et organisation du CSE. Attributions générales et rôle des élus.

### Jour 2 : Consultations, BDESE et activités sociales
Procédures de consultation, BDESE, gestion des activités sociales et culturelles (ASC).

### Jour 3 : Santé, sécurité et conditions de travail
Principes de prévention, DUER, enquêtes et inspections. Plan d'action SSCT.
""",
            Duree = 3,
            PopulationCible = PopulationCible.EluCSE,
            CapaciteMaximale = 15,
            FormateurNom = "Martin",
            FormateurPrenom = "Pierre",
        };

        var coursPdt = new Cours
        {
            Id = Guid.NewGuid(),
            Nom = "Formation Président de CSE : Piloter le dialogue social",
            Chapo = "Maîtrisez votre posture et vos obligations légales dans la conduite du dialogue social.",
            Description = """
## Objectifs

Cette formation s'adresse aux présidents de CSE, qu'ils soient employeurs ou délégataires. Elle leur permet de :

- Comprendre leur rôle légal face aux élus du CSE
- Préparer et conduire efficacement les réunions CSE
- Respecter les obligations de consultation et d'information
- Gérer les situations de désaccord et les recours d'experts

## Programme

### Jour 1 : Obligations et posture du Président de CSE
Cadre légal, attributions de l'employeur-président, préparation des réunions et ordre du jour.

### Jour 2 : Consultations, information et gestion des conflits
Conduire les consultations obligatoires, traiter les demandes d'expertise, gérer les procès-verbaux et les désaccords.
""",
            Duree = 2,
            PopulationCible = PopulationCible.PresidentCSE,
            CapaciteMaximale = 8,
            FormateurNom = "Bernard",
            FormateurPrenom = "Sophie",
        };

        db.Cours.AddRange(cours5j, cours3j, coursPdt);
        await db.SaveChangesAsync();

        // ── Sessions ───────────────────────────────────────────────────────────

        var today = DateTime.UtcNow.Date;

        var sessions = new[]
        {
            new Session { Id = Guid.NewGuid(), CoursId = cours5j.Id, DateDebut = today.AddDays(14), ModeDelivrance = ModeDelivrance.Presentiel },
            new Session { Id = Guid.NewGuid(), CoursId = cours5j.Id, DateDebut = today.AddDays(35), ModeDelivrance = ModeDelivrance.ADistance },
            new Session { Id = Guid.NewGuid(), CoursId = cours3j.Id, DateDebut = today.AddDays(21), ModeDelivrance = ModeDelivrance.Presentiel },
            new Session { Id = Guid.NewGuid(), CoursId = cours3j.Id, DateDebut = today.AddDays(63), ModeDelivrance = ModeDelivrance.Presentiel },
            new Session { Id = Guid.NewGuid(), CoursId = coursPdt.Id, DateDebut = today.AddDays(28), ModeDelivrance = ModeDelivrance.Presentiel },
            new Session { Id = Guid.NewGuid(), CoursId = coursPdt.Id, DateDebut = today.AddDays(49), ModeDelivrance = ModeDelivrance.ADistance },
        };

        db.Sessions.AddRange(sessions);
        await db.SaveChangesAsync();

        // ── Participants (première session) ────────────────────────────────────

        var firstSession = sessions[0];
        db.Participants.AddRange(
            new Participant { Id = Guid.NewGuid(), SessionId = firstSession.Id, Nom = "Leclerc", Prenom = "Alice", Email = "alice.leclerc@studio-rouchon.fr", NomEntreprise = "Studio Rouchon" },
            new Participant { Id = Guid.NewGuid(), SessionId = firstSession.Id, Nom = "Nohra", Prenom = "Patrick", Email = "p.nohra@st-vincent-de-paul.org", NomEntreprise = "Société Saint-Vincent-de-Paul" },
            new Participant { Id = Guid.NewGuid(), SessionId = firstSession.Id, Nom = "Brenguier", Prenom = "Olivier", Email = "o.brenguier@studio-rouchon.fr", NomEntreprise = "Studio Rouchon" }
        );
        await db.SaveChangesAsync();

        logger.LogInformation("Demo data seeded: {CoursCount} cours, {SessionCount} sessions.", 3, sessions.Length);
    }
}
