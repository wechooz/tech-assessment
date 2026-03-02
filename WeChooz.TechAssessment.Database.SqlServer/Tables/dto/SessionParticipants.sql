CREATE TABLE [dbo].[SessionParticipants]
(
    [SessionId]     INT NOT NULL,
    [ParticipantId] INT NOT NULL,

    CONSTRAINT [PK_SessionParticipants] PRIMARY KEY CLUSTERED ([SessionId], [ParticipantId]),
    CONSTRAINT [FK_SessionParticipants_Sessions] FOREIGN KEY ([SessionId]) REFERENCES [dbo].[Sessions]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SessionParticipants_Participants] FOREIGN KEY ([ParticipantId]) REFERENCES [dbo].[Participants]([Id]) ON DELETE CASCADE
);