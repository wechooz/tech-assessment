CREATE TABLE [dbo].[Enrollment]
(
    [SessionId] INT NOT NULL,
    [ParticipantId] INT NOT NULL,
    CONSTRAINT [PK_Enrollment] PRIMARY KEY CLUSTERED ([SessionId], [ParticipantId]),
    CONSTRAINT [FK_Enrollment_Session] FOREIGN KEY ([SessionId]) REFERENCES [dbo].[Session] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Enrollment_Participant] FOREIGN KEY ([ParticipantId]) REFERENCES [dbo].[Participant] ([Id]) ON DELETE CASCADE
);
GO
