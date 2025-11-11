CREATE TABLE [dbo].[Participant]
(
    [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Participant] PRIMARY KEY,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(256) NOT NULL,
    [CompanyName] NVARCHAR(200) NULL,
    [AdminNote] NVARCHAR(1024) NULL,
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Participant_CreatedAt] DEFAULT (SYSUTCDATETIME()),
    [UpdatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Participant_UpdatedAt] DEFAULT (SYSUTCDATETIME())
);
GO

CREATE NONCLUSTERED INDEX [IX_Participant_Email] ON [dbo].[Participant] ([Email]);
GO
