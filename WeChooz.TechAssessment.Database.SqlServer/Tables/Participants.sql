CREATE TABLE [dbo].[Participants] (
    [Id]          UNIQUEIDENTIFIER DEFAULT NEWID() NOT NULL,
    [FirstName]   NVARCHAR (100) NOT NULL,
    [LastName]    NVARCHAR (100) NOT NULL,
    [Email]       NVARCHAR (255) NOT NULL,
    [CompanyName] NVARCHAR (200) NOT NULL,
    CONSTRAINT [PK_Participants] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Participants_Email] UNIQUE ([Email])
);

GO
CREATE NONCLUSTERED INDEX [IX_Participants_Email]
    ON [dbo].[Participants]([Email] ASC);
