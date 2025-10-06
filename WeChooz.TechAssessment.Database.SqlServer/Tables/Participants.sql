CREATE TABLE [dbo].[Participants] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [FirstName]   NVARCHAR (100) NOT NULL,
    [LastName]    NVARCHAR (100) NOT NULL,
    [Email]       NVARCHAR (320) NOT NULL,
    [CompanyName] NVARCHAR (200) NOT NULL,

    CONSTRAINT [PK_Participants] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Participants_Email] UNIQUE NONCLUSTERED ([Email] ASC),
);