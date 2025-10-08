using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Enums;
using WeChooz.TechAssessment.Web.Infrastructure.Data;

namespace WeChooz.TechAssessment.Web.Infrastructure.Services;

public class DatabaseSeedingService
{
    private readonly AppDbContext _context;

    public DatabaseSeedingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (await _context.Trainers.AnyAsync())
        {
            Console.WriteLine("Database already seeded. Skipping seed operation.");
            return;
        }

        Console.WriteLine("Seeding database with sample data...");

        try
        {
            await SeedTrainersAsync();
            await SeedCoursesAsync();
            await SeedParticipantsAsync();
            await SeedSessionsAsync();

            Console.WriteLine("Database seeding completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during database seeding: {ex.Message}");
            throw;
        }
    }

    private async Task SeedTrainersAsync()
    {
        var trainers = new List<Trainer>
        {
            new() { FirstName = "Marie", LastName = "Dubois" },
            new() { FirstName = "Pierre", LastName = "Martin" },
            new() { FirstName = "Sophie", LastName = "Leroy" },
            new() { FirstName = "Jean", LastName = "Moreau" },
            new() { FirstName = "Isabelle", LastName = "Garcia" }
        };

        await _context.Trainers.AddRangeAsync(trainers);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Seeded {trainers.Count} trainers");
    }

    private async Task SeedCoursesAsync()
    {
        var trainers = await _context.Trainers.ToListAsync();

        var courses = new List<Course>
        {
            new()
            {
                Name = "Formation CSE : Les fondamentaux",
                ShortDescription = "Découvrez les bases du fonctionnement du CSE, ses missions et son cadre juridique.",
                LongDescriptionMarkdown = @"# Formation CSE : Les fondamentaux

Cette formation vous permettra de **maîtriser les bases** du Comité Social et Économique.

## Objectifs pédagogiques
- Comprendre le rôle et les missions du CSE
- Maîtriser le cadre juridique applicable
- Identifier les acteurs et leurs responsabilités

## Contenu de la formation
### Module 1 : Introduction au CSE
- Historique et évolution des instances représentatives
- Mise en place du CSE dans l'entreprise

### Module 2 : Missions et prérogatives
- Attributions économiques et sociales
- Moyens d'action et ressources

### Module 3 : Fonctionnement pratique
- Organisation des réunions
- Processus de décision et vote

Cette formation est **indispensable** pour tout nouvel élu du CSE.",
                DurationDays = 2,
                TargetAudience = Audience.Elected,
                MaxCapacity = 12,
                TrainerId = trainers[0].Id
            },
            new()
            {
                Name = "CSE : Expertise comptable et financière",
                ShortDescription = "Approfondissez vos connaissances en analyse financière pour mieux exercer vos missions économiques.",
                LongDescriptionMarkdown = @"# CSE : Expertise comptable et financière

Une formation **spécialisée** pour développer vos compétences d'analyse économique et financière.

## Public cible
Formation destinée aux membres du CSE ayant déjà une première expérience.

## Programme détaillé
### Analyse des documents comptables
- Lecture du bilan et compte de résultat
- Comprendre les annexes comptables
- Identifier les indicateurs clés

### Outils d'analyse financière
- Ratios de rentabilité, liquidité, solvabilité
- Évolution de la situation financière
- Détection des signaux d'alerte

### Mise en pratique
- Études de cas réels
- Simulation d'analyse d'entreprise
- Préparation aux consultations obligatoires

**Prérequis** : Avoir suivi la formation ""CSE : Les fondamentaux"" ou justifier d'une expérience équivalente.",
                DurationDays = 3,
                TargetAudience = Audience.Elected,
                MaxCapacity = 8,
                TrainerId = trainers[1].Id
            },
            new()
            {
                Name = "Formation Président de CSE",
                ShortDescription = "Maîtrisez votre rôle de président : animation, gestion des conflits et responsabilités juridiques.",
                LongDescriptionMarkdown = @"# Formation Président de CSE

Formation **spécialement conçue** pour les présidents de CSE et futurs présidents.

## Compétences visées
- Animer efficacement les réunions
- Gérer les relations avec les élus
- Maîtriser les aspects juridiques

## Contenu pédagogique
### Leadership et animation
- Techniques d'animation de réunion
- Gestion des personnalités difficiles
- Communication assertive

### Aspects juridiques
- Responsabilités du président
- Cadre légal des décisions
- Prévention des risques juridiques

### Gestion des conflits
- Médiation entre parties
- Techniques de négociation
- Résolution de problèmes

### Cas pratiques
- Mises en situation réelles
- Jeux de rôles
- Retour d'expérience entre participants

Cette formation combine **théorie et pratique** pour une efficacité maximale.",
                DurationDays = 2,
                TargetAudience = Audience.Presidents,
                MaxCapacity = 10,
                TrainerId = trainers[2].Id
            },
            new()
            {
                Name = "Santé, sécurité et conditions de travail",
                ShortDescription = "Exercez pleinement vos missions SSCT : prévention, enquêtes et amélioration des conditions de travail.",
                LongDescriptionMarkdown = @"# Santé, sécurité et conditions de travail (SSCT)

Formation complète sur les **missions SSCT** du CSE.

## Objectifs
- Maîtriser la réglementation SSCT
- Conduire des enquêtes efficaces
- Proposer des améliorations concrètes

## Programme
### Cadre réglementaire
- Code du travail et SSCT
- Obligations de l'employeur
- Droits et devoirs des élus

### Méthodes d'investigation
- Techniques d'enquête après accident
- Analyse des risques professionnels
- Inspection des lieux de travail

### Prévention et amélioration
- Document unique d'évaluation des risques
- Plan de prévention
- Propositions d'amélioration

### Outils et ressources
- Utilisation des heures de délégation
- Recours à l'expertise
- Partenaires externes (médecine du travail, inspection...)

**Formation pratique** avec exercices sur le terrain et études de cas sectoriels.",
                DurationDays = 3,
                TargetAudience = Audience.Elected,
                MaxCapacity = 15,
                TrainerId = trainers[3].Id
            },
            new()
            {
                Name = "Budget et gestion du CSE",
                ShortDescription = "Optimisez la gestion budgétaire de votre CSE : budget de fonctionnement et activités sociales.",
                LongDescriptionMarkdown = @"# Budget et gestion du CSE

Maîtrisez la **gestion financière** et budgétaire de votre comité.

## Compétences développées
- Élaborer et suivre un budget
- Optimiser l'utilisation des ressources
- Respecter les obligations comptables

## Modules de formation
### Budget de fonctionnement
- Calcul de la subvention de fonctionnement
- Postes de dépenses autorisés
- Suivi budgétaire et reporting

### Activités sociales et culturelles
- Budget ASC et ses spécificités
- Types d'activités finançables
- Gestion des prestataires

### Comptabilité du CSE
- Obligations comptables
- Tenue des comptes
- Contrôle et audit

### Optimisation et bonnes pratiques
- Mutualisation inter-CSE
- Négociation avec les fournisseurs
- Évaluation de l'efficacité des actions

**Formation très opérationnelle** avec outils pratiques et modèles de documents.",
                DurationDays = 2,
                TargetAudience = Audience.Elected,
                MaxCapacity = 12,
                TrainerId = trainers[4].Id
            },
            new()
            {
                Name = "Négociation et dialogue social",
                ShortDescription = "Développez vos compétences de négociation pour un dialogue social constructif et efficace.",
                LongDescriptionMarkdown = @"# Négociation et dialogue social

Perfectionnez vos **techniques de négociation** pour un dialogue social de qualité.

## Public
Formation destinée aux élus expérimentés et aux présidents de CSE.

## Objectifs pédagogiques
- Maîtriser les techniques de négociation
- Construire des relations durables
- Obtenir des résultats concrets

## Contenu détaillé
### Fondamentaux de la négociation
- Préparation et stratégie
- Identification des enjeux et positions
- Techniques d'argumentation

### Communication et relation
- Écoute active et empathie
- Gestion des émotions
- Construction de la confiance

### Négociation collective
- Cadre juridique des accords
- Processus de négociation d'entreprise
- Suivi et mise en œuvre des accords

### Pratique intensive
- Simulations de négociation
- Analyse vidéo des comportements
- Débriefing individualisé

**Méthodes pédagogiques** : 70% de pratique, jeux de rôles, cas d'entreprise réels.",
                DurationDays = 4,
                TargetAudience = Audience.Presidents,
                MaxCapacity = 8,
                TrainerId = trainers[0].Id
            }
        };

        await _context.Courses.AddRangeAsync(courses);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Seeded {courses.Count} courses");
    }

    private async Task SeedParticipantsAsync()
    {
        var participants = new List<Participant>
        {
            new() { FirstName = "Alice", LastName = "Dupont", Email = "alice.dupont@entreprise-a.fr", CompanyName = "Entreprise Alpha SA" },
            new() { FirstName = "Bob", LastName = "Bernard", Email = "bob.bernard@entreprise-a.fr", CompanyName = "Entreprise Alpha SA" },
            new() { FirstName = "Claire", LastName = "Rousseau", Email = "claire.rousseau@beta-corp.fr", CompanyName = "Beta Corporation" },
            new() { FirstName = "David", LastName = "Petit", Email = "david.petit@beta-corp.fr", CompanyName = "Beta Corporation" },
            new() { FirstName = "Emma", LastName = "Roux", Email = "emma.roux@gamma-industries.fr", CompanyName = "Gamma Industries" },
            new() { FirstName = "François", LastName = "Laurent", Email = "francois.laurent@delta-sa.fr", CompanyName = "Delta SA" },
            new() { FirstName = "Gaëlle", LastName = "Simon", Email = "gaelle.simon@epsilon-group.fr", CompanyName = "Epsilon Group" },
            new() { FirstName = "Henri", LastName = "Michel", Email = "henri.michel@zeta-tech.fr", CompanyName = "Zeta Technologies" },
            new() { FirstName = "Isabelle", LastName = "Lefevre", Email = "isabelle.lefevre@eta-services.fr", CompanyName = "Eta Services" },
            new() { FirstName = "Julien", LastName = "Moreau", Email = "julien.moreau@theta-consulting.fr", CompanyName = "Theta Consulting" },
            new() { FirstName = "Karine", LastName = "Andre", Email = "karine.andre@iota-solutions.fr", CompanyName = "Iota Solutions" },
            new() { FirstName = "Louis", LastName = "Blanc", Email = "louis.blanc@kappa-industries.fr", CompanyName = "Kappa Industries" },
            new() { FirstName = "Marie", LastName = "Girard", Email = "marie.girard@lambda-corp.fr", CompanyName = "Lambda Corporation" },
            new() { FirstName = "Nicolas", LastName = "Faure", Email = "nicolas.faure@mu-enterprises.fr", CompanyName = "Mu Enterprises" },
            new() { FirstName = "Olivia", LastName = "Vidal", Email = "olivia.vidal@nu-systems.fr", CompanyName = "Nu Systems" }
        };

        await _context.Participants.AddRangeAsync(participants);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Seeded {participants.Count} participants");
    }

    private async Task SeedSessionsAsync()
    {
        var courses = await _context.Courses.ToListAsync();
        var participants = await _context.Participants.ToListAsync();

        var sessions = new List<Session>
        {
            new()
            {
                CourseId = courses[0].Id,
                StartDate = DateTime.Now.AddDays(-30),
                Mode = SessionMode.InPerson,
                Participants = participants.Take(8).ToList()
            },
            new()
            {
                CourseId = courses[0].Id,
                StartDate = DateTime.Now.AddDays(15),
                Mode = SessionMode.Hybrid,
                Participants = participants.Skip(7).Take(6).ToList()
            },
            new()
            {
                CourseId = courses[1].Id,
                StartDate = DateTime.Now.AddDays(22),
                Mode = SessionMode.InPerson,
                Participants = participants.Skip(3).Take(5).ToList()
            },
            new()
            {
                CourseId = courses[2].Id,
                StartDate = DateTime.Now.AddDays(8),
                Mode = SessionMode.Online,
                Participants = participants.Skip(10).Take(4).ToList()
            },
            new()
            {
                CourseId = courses[3].Id,
                StartDate = DateTime.Now.AddDays(35),
                Mode = SessionMode.InPerson,
                Participants = participants.Take(10).ToList()
            },
            new()
            {
                CourseId = courses[4].Id,
                StartDate = DateTime.Now.AddDays(45),
                Mode = SessionMode.Hybrid,
                Participants = participants.Skip(5).Take(7).ToList()
            },
            new()
            {
                CourseId = courses[5].Id,
                StartDate = DateTime.Now.AddDays(60),
                Mode = SessionMode.InPerson,
                Participants = participants.Skip(8).Take(6).ToList()
            },
            new()
            {
                CourseId = courses[0].Id,
                StartDate = DateTime.Now.AddDays(75),
                Mode = SessionMode.Online,
                Participants = new List<Participant>()
            }
        };

        await _context.Sessions.AddRangeAsync(sessions);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Seeded {sessions.Count} sessions with participant enrollments");
    }
}
