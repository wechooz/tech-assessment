SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[dbo].[Trainer]', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[Trainer]
        (
            [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Trainer] PRIMARY KEY,
            [FirstName] NVARCHAR(100) NOT NULL,
            [LastName] NVARCHAR(100) NOT NULL,
            [Email] NVARCHAR(256) NOT NULL CONSTRAINT [UQ_Trainer_Email] UNIQUE
        );
    END;

    IF OBJECT_ID(N'[dbo].[Course]', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[Course]
        (
            [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Course] PRIMARY KEY,
            [Title] NVARCHAR(200) NOT NULL,
            [ShortDescription] NVARCHAR(400) NULL,
            [LongDescriptionMarkdown] NVARCHAR(MAX) NULL,
            [LongDescriptionHtml] NVARCHAR(MAX) NULL,
            [Audience] NVARCHAR(32) NOT NULL,
            [DeliveryMode] NVARCHAR(32) NOT NULL,
            [DurationDays] INT NULL,
            [MaxCapacity] INT NULL,
            [DefaultTrainerId] INT NULL,
            [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Course_CreatedAt] DEFAULT SYSUTCDATETIME(),
            CONSTRAINT [FK_Course_DefaultTrainer] FOREIGN KEY ([DefaultTrainerId]) REFERENCES [dbo].[Trainer] ([Id])
        );
    END;

    IF OBJECT_ID(N'[dbo].[Participant]', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[Participant]
        (
            [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Participant] PRIMARY KEY,
            [FirstName] NVARCHAR(100) NOT NULL,
            [LastName] NVARCHAR(100) NOT NULL,
            [Email] NVARCHAR(256) NOT NULL,
            [CompanyName] NVARCHAR(200) NULL,
            [AdminNote] NVARCHAR(1024) NULL,
            [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Participant_CreatedAt] DEFAULT SYSUTCDATETIME(),
            [UpdatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Participant_UpdatedAt] DEFAULT SYSUTCDATETIME()
        );
    END;

    IF OBJECT_ID(N'[dbo].[Session]', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[Session]
        (
            [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Session] PRIMARY KEY,
            [CourseId] INT NOT NULL,
            [TrainerId] INT NULL,
            [StartDate] DATETIME2 NOT NULL,
            [DurationHours] INT NOT NULL CONSTRAINT [CK_Session_DurationHours_Positive] CHECK ([DurationHours] > 0),
            [SeatsTotal] INT NOT NULL CONSTRAINT [CK_Session_SeatsTotal_NonNegative] CHECK ([SeatsTotal] >= 0),
            [SeatsTaken] INT NOT NULL CONSTRAINT [DF_Session_SeatsTaken] DEFAULT (0),
            [DeliveryMode] NVARCHAR(32) NOT NULL,
            [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Session_CreatedAt] DEFAULT SYSUTCDATETIME(),
            CONSTRAINT [CK_Session_SeatsTaken_Range] CHECK ([SeatsTaken] >= 0 AND [SeatsTaken] <= [SeatsTotal]),
            CONSTRAINT [FK_Session_Course] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Course] ([Id]),
            CONSTRAINT [FK_Session_Trainer] FOREIGN KEY ([TrainerId]) REFERENCES [dbo].[Trainer] ([Id])
        );
    END;

    IF OBJECT_ID(N'[dbo].[Enrollment]', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[Enrollment]
        (
            [SessionId] INT NOT NULL,
            [ParticipantId] INT NOT NULL,
            CONSTRAINT [PK_Enrollment] PRIMARY KEY CLUSTERED ([SessionId], [ParticipantId]),
            CONSTRAINT [FK_Enrollment_Session] FOREIGN KEY ([SessionId]) REFERENCES [dbo].[Session] ([Id]) ON DELETE CASCADE,
            CONSTRAINT [FK_Enrollment_Participant] FOREIGN KEY ([ParticipantId]) REFERENCES [dbo].[Participant] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Course_Audience' AND object_id = OBJECT_ID(N'[dbo].[Course]'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Course_Audience] ON [dbo].[Course] ([Audience]);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Course_DeliveryMode' AND object_id = OBJECT_ID(N'[dbo].[Course]'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Course_DeliveryMode] ON [dbo].[Course] ([DeliveryMode]);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Participant_Email' AND object_id = OBJECT_ID(N'[dbo].[Participant]'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Participant_Email] ON [dbo].[Participant] ([Email]);
    END;


    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Session_StartDate' AND object_id = OBJECT_ID(N'[dbo].[Session]'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Session_StartDate] ON [dbo].[Session] ([StartDate]);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Session_CourseId' AND object_id = OBJECT_ID(N'[dbo].[Session]'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Session_CourseId] ON [dbo].[Session] ([CourseId]);
    END;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO

PRINT N'Insertion des formateurs de démonstration...';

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

PRINT N'Insertion des cours de démonstration...';

MERGE [dbo].[Course] AS target
USING (VALUES
    (N'Atelier Gouvernance Locale', N'Comprendre les principes essentiels de la gouvernance locale.', N'## Atelier Gouvernance Locale

Une journée complète pour couvrir les responsabilités clés et les leviers d''action.

- Diagnostic des obligations locales
- Ateliers pratiques en sous-groupes
- Plan d''action immédiat', N'<p>Une journée complète pour couvrir les responsabilités clés et les leviers d''action.</p>', N'elu', N'presentiel', 2, 18, N'amelie.guillot@wechooz.fr'),
    (N'Leadership Présidentiel', N'Outiller les présidents pour animer leurs équipes.', N'## Leadership Présidentiel

Focus sur la communication stratégique et la prise de décision collective avec des cas pratiques et un plan d''actions.

1. Comprendre les attentes des équipes
2. Structurer des messages clairs
3. Piloter la dynamique collective', N'<p>Focus sur la communication stratégique et la prise de décision collective.</p>', N'president', N'distance', 3, 20, N'louis.morel@wechooz.fr'),
    (N'Mobilisation Citoyenne', N'Créer du lien avec les habitants et partenaires.', N'## Mobilisation Citoyenne

Méthodes pratiques pour organiser des rencontres hybrides et mesurer leur impact.

> Chaque module s''appuie sur des retours d''expérience terrain.

- Gabarits d''engagement
- Outils de suivi de participation', N'<p>Méthodes pratiques pour organiser des rencontres hybrides et mesurer leur impact.</p>', N'elu', N'distance', 2, 24, N'nora.petit@wechooz.fr'),
    (N'Concertation Territoriale Moderne', N'Mettre en place une concertation efficace avec les territoires.', N'## Concertation Territoriale Moderne

Ateliers immersifs pour structurer les réunions publiques et aligner les messages locaux.

### Objectifs
- Clarifier le cadre de concertation
- Partager une grille de lecture commune
- Formaliser les prochaines étapes', N'<p>Ateliers immersifs pour structurer les réunions publiques et aligner les messages locaux.</p>', N'elu', N'presentiel', 1, 16, N'nora.petit@wechooz.fr'),
    (N'Pilotage Stratégique du CSE', N'Structurer une feuille de route pérenne pour le CSE.', N'## Pilotage Stratégique du CSE

Outils concrets pour suivre les indicateurs et prioriser les chantiers collectifs.

- Analyse des risques sociaux
- Tableaux de bord collaboratifs
- Calendrier de dialogue social', N'<p>Outils concrets pour suivre les indicateurs et prioriser les chantiers collectifs.</p>', N'president', N'distance', 2, 15, N'ismael.bernard@wechooz.fr'),
    (N'Communication de Crise Sociale', N'Adopter les bons réflexes face aux situations sensibles.', N'## Communication de Crise Sociale

Simulations de crise et plans de communication multicanal.

- Exercices filmés
- Argumentaires prêts à l''emploi
- Kit de réponse rapide', N'<p>Simulations de crise et plans de communication multicanal.</p>', N'president', N'presentiel', 2, 12, N'amelie.guillot@wechooz.fr')
) AS source ([Title], [ShortDescription], [LongDescriptionMarkdown], [LongDescriptionHtml], [Audience], [DeliveryMode], [DurationDays], [MaxCapacity], [DefaultTrainerEmail])
    ON target.[Title] = source.[Title]
WHEN NOT MATCHED THEN
    INSERT ([Title], [ShortDescription], [LongDescriptionMarkdown], [LongDescriptionHtml], [Audience], [DeliveryMode], [DurationDays], [MaxCapacity], [DefaultTrainerId])
    VALUES (
        source.[Title],
        source.[ShortDescription],
        source.[LongDescriptionMarkdown],
        source.[LongDescriptionHtml],
        source.[Audience],
        source.[DeliveryMode],
        source.[DurationDays],
        source.[MaxCapacity],
        (SELECT [Id] FROM [dbo].[Trainer] WHERE [Email] = source.[DefaultTrainerEmail])
    );
GO

PRINT N'Insertion des sessions de démonstration...';

DECLARE @UtcNow DATETIME2 = SYSUTCDATETIME();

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

PRINT N'Insertion des participants de démonstration...';

DECLARE @Now DATETIME2 = SYSUTCDATETIME();

MERGE [dbo].[Participant] AS target
USING (VALUES
    (N'Camille', N'Duval', N'camille.duval@territoires.fr', N'Collectif Horizon', N'Souhaite recevoir un kit de mobilisation.', CAST('2024-12-05T09:45:00Z' AS DATETIME2), CAST('2024-12-05T09:45:00Z' AS DATETIME2)),
    (N'Mehdi', N'Lefort', N'mehdi.lefort@cse-express.fr', N'CSE Express', NULL, CAST('2024-11-20T11:20:00Z' AS DATETIME2), CAST('2024-11-20T11:20:00Z' AS DATETIME2)),
    (N'Salomé', N'Perrier', N'salome.perrier@capconseil.fr', N'Cap Conseil', N'Attente de validation interne.', CAST('2024-12-12T16:10:00Z' AS DATETIME2), CAST('2024-12-12T16:10:00Z' AS DATETIME2)),
    (N'Hugo', N'Vanel', N'hugo.vanel@lumatech.fr', N'LumaTech', NULL, CAST('2024-12-18T10:00:00Z' AS DATETIME2), CAST('2024-12-18T10:00:00Z' AS DATETIME2)),
    (N'Léa', N'Besson', N'lea.besson@urbania.fr', N'Urbania', N'A participé à la session pilote.', CAST('2024-11-15T14:30:00Z' AS DATETIME2), CAST('2024-11-15T14:30:00Z' AS DATETIME2)),
    (N'Noam', N'Carpentier', N'noam.carpentier@dialogue.fr', N'Dialogue & Co', NULL, CAST('2024-12-03T08:10:00Z' AS DATETIME2), CAST('2024-12-03T08:10:00Z' AS DATETIME2))
) AS source (
    [FirstName],
    [LastName],
    [Email],
    [CompanyName],
    [AdminNote],
    [CreatedAtValue],
    [UpdatedAtValue]
)
    ON LOWER(target.[Email]) = LOWER(source.[Email])
WHEN MATCHED THEN
    UPDATE SET
        target.[FirstName] = source.[FirstName],
        target.[LastName] = source.[LastName],
        target.[CompanyName] = source.[CompanyName],
        target.[AdminNote] = source.[AdminNote],
        target.[UpdatedAt] = source.[UpdatedAtValue]
WHEN NOT MATCHED THEN
    INSERT (
        [FirstName],
        [LastName],
        [Email],
        [CompanyName],
        [AdminNote],
        [CreatedAt],
        [UpdatedAt]
    )
    VALUES (
        source.[FirstName],
        source.[LastName],
        source.[Email],
        source.[CompanyName],
        source.[AdminNote],
        source.[CreatedAtValue],
        source.[UpdatedAtValue]
    );
GO

PRINT N'Insertion des inscriptions de démonstration...';

;WITH ParticipantRefs AS (
    SELECT [Email], [Id]
    FROM [dbo].[Participant]
),
CourseRefs AS (
    SELECT [Title], [Id]
    FROM [dbo].[Course]
),
SessionRefs AS (
    SELECT s.[Id], c.[Title], s.[StartDate]
    FROM [dbo].[Session] AS s
    JOIN [dbo].[Course] AS c ON c.[Id] = s.[CourseId]
),
SourceEnrollments AS (
    SELECT *
    FROM (VALUES
        (N'camille.duval@territoires.fr', N'Atelier Gouvernance Locale', CAST('2025-01-08T09:00:00' AS DATETIME2)),
        (N'camille.duval@territoires.fr', N'Mobilisation Citoyenne', CAST('2025-03-12T10:00:00' AS DATETIME2)),
        (N'mehdi.lefort@cse-express.fr', N'Leadership Présidentiel', CAST('2025-01-22T13:00:00' AS DATETIME2)),
        (N'mehdi.lefort@cse-express.fr', N'Communication de Crise Sociale', CAST('2025-03-19T09:00:00' AS DATETIME2)),
        (N'salome.perrier@capconseil.fr', N'Concertation Territoriale Moderne', CAST('2025-01-29T09:30:00' AS DATETIME2)),
        (N'salome.perrier@capconseil.fr', N'Pilotage Stratégique du CSE', CAST('2025-02-18T14:00:00' AS DATETIME2)),
        (N'hugo.vanel@lumatech.fr', N'Mobilisation Citoyenne', CAST('2025-02-05T10:00:00' AS DATETIME2)),
        (N'lea.besson@urbania.fr', N'Atelier Gouvernance Locale', CAST('2025-02-12T09:00:00' AS DATETIME2)),
        (N'noam.carpentier@dialogue.fr', N'Leadership Présidentiel', CAST('2025-03-05T13:00:00' AS DATETIME2))
    ) AS v ([ParticipantEmail], [CourseTitle], [StartDate])
)
INSERT INTO [dbo].[Enrollment] ([SessionId], [ParticipantId])
SELECT
    s.[Id],
    p.[Id]
FROM SourceEnrollments AS src
JOIN ParticipantRefs AS p ON LOWER(p.[Email]) = LOWER(src.[ParticipantEmail])
JOIN CourseRefs AS c ON c.[Title] = src.[CourseTitle]
JOIN SessionRefs AS s ON s.[Title] = c.[Title] AND s.[StartDate] = src.[StartDate]
LEFT JOIN [dbo].[Enrollment] AS existing ON existing.[SessionId] = s.[Id] AND existing.[ParticipantId] = p.[Id]
WHERE existing.[SessionId] IS NULL;
GO

PRINT N'Mise à jour des places réservées en fonction des inscriptions...';

UPDATE s
SET [SeatsTaken] = ISNULL(cnt.[CountValue], 0)
FROM [dbo].[Session] AS s
OUTER APPLY (
    SELECT COUNT(*) AS [CountValue]
    FROM [dbo].[Enrollment] AS e
    WHERE e.[SessionId] = s.[Id]
) AS cnt;
GO
