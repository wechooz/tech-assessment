CREATE TABLE [dbo].[Users]
(
    [Id]            INT IDENTITY(1,1) NOT NULL,
    [Email]         NVARCHAR(256)      NOT NULL,
    [PasswordHash]  NVARCHAR(512)      NOT NULL,
    [FullName]      NVARCHAR(200)      NULL,
    [Role]          NVARCHAR(50)       NOT NULL CONSTRAINT [DF_Users_Role] DEFAULT ('sales'),
    [IsActive]      BIT                NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
    [CreatedAt]     DATETIME2(0)       NOT NULL CONSTRAINT [DF_Users_CreatedAt] DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
);