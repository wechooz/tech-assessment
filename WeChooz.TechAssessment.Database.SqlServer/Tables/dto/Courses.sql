CREATE TABLE [dbo].[Courses]
(
    [Id]                INT IDENTITY(1,1) NOT NULL,
    [Name]              NVARCHAR(200) NOT NULL,
    [Chapo]             NVARCHAR(400) NOT NULL,
    [DescriptionMarkdown] NVARCHAR(MAX) NOT NULL,
    [DurationDays]      INT NOT NULL,
    [TargetPopulation]  INT NOT NULL, -- 0=elu, 1=president
    [MaxCapacity]       INT NOT NULL,
    [TrainerFirstName]  NVARCHAR(120) NOT NULL,
    [TrainerLastName]   NVARCHAR(120) NOT NULL,

    CONSTRAINT [PK_Courses] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [CK_Courses_DurationDays] CHECK ([DurationDays] > 0),
    CONSTRAINT [CK_Courses_MaxCapacity] CHECK ([MaxCapacity] > 0),
    CONSTRAINT [CK_Courses_TargetPopulation] CHECK ([TargetPopulation] IN (0,1))
);