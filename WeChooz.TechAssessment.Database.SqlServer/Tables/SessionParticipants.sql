CREATE TABLE [dbo].[SessionParticipants] (
    [SessionId]     INT           NOT NULL,
    [ParticipantId] INT           NOT NULL,
    [RegistrationDate] DATETIME2 (7) DEFAULT (SYSDATETIME()) NOT NULL,

    CONSTRAINT [PK_SessionParticipants] PRIMARY KEY CLUSTERED ([SessionId] ASC, [ParticipantId] ASC),
    CONSTRAINT [FK_SessionParticipants_Sessions] FOREIGN KEY ([SessionId]) REFERENCES [dbo].[Sessions] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SessionParticipants_Participants] FOREIGN KEY ([ParticipantId]) REFERENCES [dbo].[Participants] ([Id]) ON DELETE CASCADE,
);