CREATE TABLE [dbo].[Participants]
(
    [Id]        INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(120) NOT NULL,
    [LastName]  NVARCHAR(120) NOT NULL,
    [Email]     NVARCHAR(254) NOT NULL,
    [Company]   NVARCHAR(200) NOT NULL,

    CONSTRAINT [PK_Participants] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Participants_Email] UNIQUE ([Email])
);