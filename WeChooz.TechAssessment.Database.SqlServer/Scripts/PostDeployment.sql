PRINT 'Seeding sample trainers...';

MERGE [dbo].[Trainer] AS target
USING (VALUES
    (N'Amélie', N'Guillot', N'amelie.guillot@wechooz.fr'),
    (N'Louis', N'Morel', N'louis.morel@wechooz.fr'),
    (N'Nora', N'Petit', N'nora.petit@wechooz.fr'),
    (N'Ismaël', N'Bernard', N'ismael.bernard@wechooz.fr')
) AS source ([FirstName], [LastName], [Email])
    ON target.[Email] = source.[Email]
WHEN NOT MATCHED THEN
    INSERT ([FirstName], [LastName], [Email])
    VALUES (source.[FirstName], source.[LastName], source.[Email]);
GO

PRINT 'Seeding sample courses...';

MERGE [dbo].[Course] AS target
USING (VALUES
    (N'Atelier Gouvernance Locale', N'Comprendre les principes essentiels de la gouvernance locale.', N'## Atelier Gouvernance Locale

Une journée complète pour couvrir les responsabilités clés et les leviers d''action.

- Diagnostic des obligations locales
- Ateliers pratiques en sous-groupes
- Plan d''action immédiat', N'<p>Une journée complète pour couvrir les responsabilités clés et les leviers d''action.</p>', N'elu', N'presentiel'),
    (N'Leadership Présidentiel', N'Outiller les présidents pour animer leurs équipes.', N'## Leadership Présidentiel

Focus sur la communication stratégique et la prise de décision collective avec des cas pratiques et un plan d''actions.

1. Comprendre les attentes des équipes
2. Structurer des messages clairs
3. Piloter la dynamique collective', N'<p>Focus sur la communication stratégique et la prise de décision collective.</p>', N'president', N'distance'),
    (N'Mobilisation Citoyenne', N'Créer du lien avec les habitants et partenaires.', N'## Mobilisation Citoyenne

Méthodes pratiques pour organiser des rencontres hybrides et mesurer leur impact.

> Chaque module s''appuie sur des retours d''expérience terrains.

- Gabarits d''engagement
- Outils de suivi de participation', N'<p>Méthodes pratiques pour organiser des rencontres hybrides et mesurer leur impact.</p>', N'elu', N'distance'),
    (N'Concertation Territoriale Moderne', N'Mettre en place une concertation efficace avec les territoires.', N'## Concertation Territoriale Moderne

Ateliers immersifs pour structurer les réunions publiques et aligner les messages locaux.

### Objectifs
- Clarifier le cadre de concertation
- Partager une grille de lecture commune
- Formaliser les prochaines étapes', N'<p>Ateliers immersifs pour structurer les réunions publiques et aligner les messages locaux.</p>', N'elu', N'presentiel'),
    (N'Pilotage Stratégique du CSE', N'Structurer une feuille de route pérenne pour le CSE.', N'## Pilotage Stratégique du CSE

Outils concrets pour suivre les indicateurs et prioriser les chantiers collectifs.

- Analyse des risques sociaux
- Tableaux de bord collaboratifs
- Calendrier de dialogue social', N'<p>Outils concrets pour suivre les indicateurs et prioriser les chantiers collectifs.</p>', N'president', N'distance'),
    (N'Communication de Crise Sociale', N'Adopter les bons réflexes face aux situations sensibles.', N'## Communication de Crise Sociale

Simulations de crise et plans de communication multi-canal.

- Exercices filmés
- Argumentaires prêts à l''emploi
- Kit de réponse rapide', N'<p>Simulations de crise et plans de communication multi-canal.</p>', N'president', N'presentiel')
) AS source ([Title], [ShortDescription], [LongDescriptionMarkdown], [LongDescriptionHtml], [Audience], [DeliveryMode])
    ON target.[Title] = source.[Title]
WHEN NOT MATCHED THEN
    INSERT ([Title], [ShortDescription], [LongDescriptionMarkdown], [LongDescriptionHtml], [Audience], [DeliveryMode])
    VALUES (source.[Title], source.[ShortDescription], source.[LongDescriptionMarkdown], source.[LongDescriptionHtml], source.[Audience], source.[DeliveryMode]);
GO

PRINT 'Seeding sample sessions (dates are illustrative examples)...';
-- Les dates ci-dessous sont figées pour garantir un jeu de données déterministe.
;WITH CourseRefs AS (
    SELECT [Title], [Id]
    FROM [dbo].[Course]
    WHERE [Title] IN (
        N'Atelier Gouvernance Locale',
        N'Leadership Présidentiel',
        N'Mobilisation Citoyenne',
        N'Concertation Territoriale Moderne',
        N'Pilotage Stratégique du CSE',
        N'Communication de Crise Sociale'
    )
),
TrainerRefs AS (
    SELECT [Email], [Id]
    FROM [dbo].[Trainer]
    WHERE [Email] IN (
        N'amelie.guillot@wechooz.fr',
        N'louis.morel@wechooz.fr',
        N'nora.petit@wechooz.fr',
        N'ismael.bernard@wechooz.fr'
    )
),
SourceSessions AS (
    SELECT *
    FROM (VALUES
        (N'Atelier Gouvernance Locale', N'amelie.guillot@wechooz.fr', CAST('2025-01-08T09:00:00' AS DATETIME2), 6, 20, 5, N'presentiel'),
        (N'Atelier Gouvernance Locale', N'louis.morel@wechooz.fr', CAST('2025-02-12T09:00:00' AS DATETIME2), 6, 18, 0, N'presentiel'),
        (N'Atelier Gouvernance Locale', N'amelie.guillot@wechooz.fr', CAST('2025-03-26T09:00:00' AS DATETIME2), 6, 22, 7, N'presentiel'),
        (N'Leadership Présidentiel', N'amelie.guillot@wechooz.fr', CAST('2025-01-22T13:00:00' AS DATETIME2), 4, 25, 10, N'distance'),
        (N'Leadership Présidentiel', N'louis.morel@wechooz.fr', CAST('2025-03-05T13:00:00' AS DATETIME2), 4, 22, 4, N'distance'),
        (N'Mobilisation Citoyenne', N'louis.morel@wechooz.fr', CAST('2025-01-15T10:00:00' AS DATETIME2), 3, 30, 8, N'distance'),
        (N'Mobilisation Citoyenne', NULL, CAST('2025-02-05T10:00:00' AS DATETIME2), 3, 24, 0, N'presentiel'),
        (N'Mobilisation Citoyenne', N'amelie.guillot@wechooz.fr', CAST('2025-03-12T10:00:00' AS DATETIME2), 3, 24, 6, N'distance'),
        (N'Concertation Territoriale Moderne', N'nora.petit@wechooz.fr', CAST('2025-01-29T09:30:00' AS DATETIME2), 5, 16, 3, N'presentiel'),
        (N'Concertation Territoriale Moderne', N'nora.petit@wechooz.fr', CAST('2025-02-26T09:30:00' AS DATETIME2), 5, 18, 2, N'presentiel'),
        (N'Pilotage Stratégique du CSE', N'ismael.bernard@wechooz.fr', CAST('2025-02-18T14:00:00' AS DATETIME2), 4, 20, 9, N'distance'),
        (N'Communication de Crise Sociale', N'louis.morel@wechooz.fr', CAST('2025-03-19T09:00:00' AS DATETIME2), 6, 18, 11, N'presentiel')
    ) AS v ([CourseTitle], [TrainerEmail], [StartDate], [DurationHours], [SeatsTotal], [SeatsTaken], [DeliveryMode])
)
MERGE [dbo].[Session] AS target
USING (
    SELECT
        c.[Id] AS [CourseId],
        t.[Id] AS [TrainerId],
        s.[StartDate],
        s.[DurationHours],
        s.[SeatsTotal],
        s.[SeatsTaken],
        s.[DeliveryMode]
    FROM SourceSessions AS s
    INNER JOIN CourseRefs AS c ON c.[Title] = s.[CourseTitle]
    LEFT JOIN TrainerRefs AS t ON t.[Email] = s.[TrainerEmail]
) AS source
    ON target.[CourseId] = source.[CourseId]
   AND target.[StartDate] = source.[StartDate]
WHEN NOT MATCHED THEN
    INSERT (
        [CourseId],
        [TrainerId],
        [StartDate],
        [DurationHours],
        [SeatsTotal],
        [SeatsTaken],
        [DeliveryMode]
    )
    VALUES (
        source.[CourseId],
        source.[TrainerId],
        source.[StartDate],
        source.[DurationHours],
        source.[SeatsTotal],
        source.[SeatsTaken],
        source.[DeliveryMode]
    );
GO
