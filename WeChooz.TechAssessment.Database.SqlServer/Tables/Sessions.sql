CREATE TABLE [dbo].[Sessions] (
    [Id]        INT           IDENTITY (1, 1) NOT NULL,
    [CourseId]  INT           NOT NULL,
    [StartDate] DATETIME2 (7) NOT NULL,
    [Mode]      TINYINT       NOT NULL,

    CONSTRAINT [PK_Sessions] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Session_Course] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses]([Id]),
    CONSTRAINT [CK_Session_Mode] CHECK ([Mode] IN (1, 2, 3))
);