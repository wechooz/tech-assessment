CREATE TABLE [dbo].[Trainers] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [FirstName] NVARCHAR (100) NOT NULL,
    [LastName]  NVARCHAR (100) NOT NULL,

    CONSTRAINT [PK_Trainers] PRIMARY KEY CLUSTERED ([Id] ASC),
);
GO
