CREATE TABLE [dbo].[Sessions] (
    [Id]           UNIQUEIDENTIFIER DEFAULT NEWID() NOT NULL,
    [CourseId]     UNIQUEIDENTIFIER NOT NULL,
    [StartDate]    DATETIME2 (7) NOT NULL,
    [DeliveryMode] NVARCHAR (50) NOT NULL, -- 'présentiel' or 'à distance'
    -- Removed CreatedAt and UpdatedAt columns to match entity model
    CONSTRAINT [PK_Sessions] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Sessions_Courses] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [CK_Sessions_DeliveryMode] CHECK ([DeliveryMode] IN ('présentiel', 'à distance')),
    CONSTRAINT [CK_Sessions_StartDate] CHECK ([StartDate] > GETUTCDATE())
);

GO
CREATE NONCLUSTERED INDEX [IX_Sessions_CourseId]
    ON [dbo].[Sessions]([CourseId] ASC);

GO
CREATE NONCLUSTERED INDEX [IX_Sessions_StartDate]
    ON [dbo].[Sessions]([StartDate] ASC);

GO
CREATE NONCLUSTERED INDEX [IX_Sessions_DeliveryMode]
    ON [dbo].[Sessions]([DeliveryMode] ASC);
