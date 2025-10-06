CREATE TABLE [dbo].[Courses] (
    [Id]                        INT            IDENTITY (1, 1) NOT NULL,
    [Name]                      NVARCHAR (200) NOT NULL,
    [ShortDescription]          NVARCHAR (500) NOT NULL,
    [LongDescriptionMarkdown]   NVARCHAR (MAX) NOT NULL,
    [DurationDays]              INT            NOT NULL,
    [TargetAudience]            TINYINT        NOT NULL,
    [MaxCapacity]               INT            NOT NULL,
    [TrainerId]                 INT            NOT NULL,

    CONSTRAINT [PK_Courses] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Courses_Trainers] FOREIGN KEY ([TrainerId]) REFERENCES [dbo].[Trainers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [CK_Courses_TargetAudience] CHECK ([TargetAudience] IN (1, 2)),
);
GO