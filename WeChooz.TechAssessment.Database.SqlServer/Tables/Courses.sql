CREATE TABLE [dbo].[Courses] (
    [Id]                        UNIQUEIDENTIFIER DEFAULT NEWID() NOT NULL,
    [Name]                      NVARCHAR (200) NOT NULL,
    [ShortDescription]          NVARCHAR (500) NOT NULL, -- "chapo"
    [LongDescriptionMarkdown]   NVARCHAR (MAX) NOT NULL,
    [DurationDays]              INT            NOT NULL,
    [TargetAudience]            NVARCHAR (200) NOT NULL, -- 'élu' or 'président de CSE'
    [MaxCapacity]               INT            NOT NULL,
    [TrainerFirstName]          NVARCHAR (100) NOT NULL,
    [TrainerLastName]           NVARCHAR (100) NOT NULL,
    -- Removed CreatedAt and UpdatedAt columns to match entity model
    CONSTRAINT [PK_Courses] PRIMARY KEY CLUSTERED ([Id] ASC),
    -- Removed constraint to allow longer target audience descriptions
    -- CONSTRAINT [CK_Courses_TargetAudience] CHECK ([TargetAudience] IN ('élu', 'président de CSE')),
    CONSTRAINT [CK_Courses_DurationDays] CHECK ([DurationDays] >= 0),
    CONSTRAINT [CK_Courses_MaxCapacity] CHECK ([MaxCapacity] > 0)
);

GO
CREATE NONCLUSTERED INDEX [IX_Courses_TargetAudience]
    ON [dbo].[Courses]([TargetAudience] ASC);

GO
CREATE NONCLUSTERED INDEX [IX_Courses_Name]
    ON [dbo].[Courses]([Name] ASC);
