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
    [DefaultTrainerId] INT NULL CONSTRAINT [FK_Course_DefaultTrainer] REFERENCES [dbo].[Trainer] ([Id]),
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Course_CreatedAt] DEFAULT SYSUTCDATETIME()
);
GO

CREATE NONCLUSTERED INDEX [IX_Course_Audience] ON [dbo].[Course] ([Audience]);
GO

CREATE NONCLUSTERED INDEX [IX_Course_DeliveryMode] ON [dbo].[Course] ([DeliveryMode]);
GO
