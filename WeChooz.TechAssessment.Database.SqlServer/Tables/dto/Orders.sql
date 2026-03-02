CREATE TABLE [dbo].[Orders]
(
    [Id]            INT IDENTITY(1,1) NOT NULL,
    [ParticipantId] INT                NOT NULL,
    [SessionId]     INT                NOT NULL,
    [CreatedByUserId] INT              NULL,
    [Status]        NVARCHAR(30)       NOT NULL CONSTRAINT [DF_Orders_Status] DEFAULT ('created'),
    [Amount]        DECIMAL(10,2)      NOT NULL CONSTRAINT [DF_Orders_Amount] DEFAULT (0),
    [CreatedAt]     DATETIME2(0)       NOT NULL CONSTRAINT [DF_Orders_CreatedAt] DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Orders_Participants] FOREIGN KEY ([ParticipantId]) REFERENCES [dbo].[Participants]([Id]),
    CONSTRAINT [FK_Orders_Sessions] FOREIGN KEY ([SessionId]) REFERENCES [dbo].[Sessions]([Id]),
    CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([CreatedByUserId]) REFERENCES [dbo].[Users]([Id])
);