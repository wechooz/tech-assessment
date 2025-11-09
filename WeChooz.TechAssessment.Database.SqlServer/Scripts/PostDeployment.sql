PRINT 'Seeding sample trainers...';

MERGE [dbo].[Trainer] AS target
USING (VALUES
    (N'Amelie', N'Guillot', N'amelie.guillot@wechooz.fr'),
    (N'Louis', N'Morel', N'louis.morel@wechooz.fr')
) AS source ([FirstName], [LastName], [Email])
    ON target.[Email] = source.[Email]
WHEN NOT MATCHED THEN
    INSERT ([FirstName], [LastName], [Email])
    VALUES (source.[FirstName], source.[LastName], source.[Email]);
GO

PRINT 'Seeding sample courses...';

MERGE [dbo].[Course] AS target
USING (VALUES
    (N'Atelier Gouvernance Locale', N'Comprendre les principes essentiels de la gouvernance locale.', N'<p>Une journee complete pour couvrir les responsabilites cles et les leviers d''action.</p>', N'elu', N'presentiel'),
    (N'Leadership Presidentiel', N'Outiller les presidents pour animer leurs equipes.', N'<p>Focus sur la communication strategique et la prise de decision collective.</p>', N'president', N'distance'),
    (N'Mobilisation Citoyenne', N'Creer du lien avec les habitants et partenaires.', N'<p>Methodes pratiques pour organiser des rencontres hybrides et mesurer leur impact.</p>', N'elu', N'distance')
) AS source ([Title], [ShortDescription], [LongDescriptionHtml], [Audience], [DeliveryMode])
    ON target.[Title] = source.[Title]
WHEN NOT MATCHED THEN
    INSERT ([Title], [ShortDescription], [LongDescriptionHtml], [Audience], [DeliveryMode])
    VALUES (source.[Title], source.[ShortDescription], source.[LongDescriptionHtml], source.[Audience], source.[DeliveryMode]);
GO

PRINT 'Seeding sample sessions (dates are illustrative examples)...';
-- Dates below are hardcoded samples to keep the dataset deterministic.
;WITH CourseRefs AS (
    SELECT [Title], [Id]
    FROM [dbo].[Course]
    WHERE [Title] IN (
        N'Atelier Gouvernance Locale',
        N'Leadership Presidentiel',
        N'Mobilisation Citoyenne'
    )
),
TrainerRefs AS (
    SELECT [Email], [Id]
    FROM [dbo].[Trainer]
    WHERE [Email] IN (
        N'amelie.guillot@wechooz.fr',
        N'louis.morel@wechooz.fr'
    )
),
SourceSessions AS (
    SELECT *
    FROM (VALUES
        (N'Atelier Gouvernance Locale', N'amelie.guillot@wechooz.fr', CAST('2025-01-08T09:00:00' AS DATETIME2), 6, 20, 5, N'presentiel'),
        (N'Atelier Gouvernance Locale', N'louis.morel@wechooz.fr', CAST('2025-02-12T09:00:00' AS DATETIME2), 6, 18, 0, N'presentiel'),
        (N'Leadership Presidentiel', N'amelie.guillot@wechooz.fr', CAST('2025-01-22T13:00:00' AS DATETIME2), 4, 25, 10, N'distance'),
        (N'Mobilisation Citoyenne', N'louis.morel@wechooz.fr', CAST('2025-01-15T10:00:00' AS DATETIME2), 3, 30, 8, N'distance'),
        (N'Mobilisation Citoyenne', NULL, CAST('2025-02-05T10:00:00' AS DATETIME2), 3, 24, 0, N'presentiel')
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
