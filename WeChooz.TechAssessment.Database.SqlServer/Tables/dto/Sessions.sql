CREATE TABLE [dbo].[Sessions]
(
    [Id]           INT IDENTITY(1,1) NOT NULL,
    [CourseId]     INT NOT NULL,
    [StartAt]      DATETIME2(0) NOT NULL,
    [DeliveryMode] INT NOT NULL, -- 0=presentiel, 1=distance
    [IsCancelled]  BIT NOT NULL CONSTRAINT [DF_Sessions_IsCancelled] DEFAULT(0),
    [CreatedAt]    DATETIME2(0) NOT NULL CONSTRAINT [DF_Sessions_CreatedAt] DEFAULT(SYSUTCDATETIME()),

    CONSTRAINT [PK_Sessions] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_Sessions_Courses] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses]([Id]),
    CONSTRAINT [CK_Sessions_DeliveryMode] CHECK ([DeliveryMode] IN (0,1))
);