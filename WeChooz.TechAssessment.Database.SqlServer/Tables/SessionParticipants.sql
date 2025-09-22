CREATE TABLE [dbo].[SessionParticipants] (
    [Id]            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    [SessionId]     UNIQUEIDENTIFIER NOT NULL,
    [ParticipantId] UNIQUEIDENTIFIER NOT NULL,
    [Status]        NVARCHAR(50)     NOT NULL DEFAULT 'Enrolled',
    
    CONSTRAINT [PK_SessionParticipants] PRIMARY KEY CLUSTERED ([Id] ASC),
    
    CONSTRAINT [FK_SessionParticipants_Sessions] 
        FOREIGN KEY ([SessionId]) 
        REFERENCES [dbo].[Sessions] ([Id]) 
        ON DELETE CASCADE,
    
    CONSTRAINT [FK_SessionParticipants_Participants] 
        FOREIGN KEY ([ParticipantId]) 
        REFERENCES [dbo].[Participants] ([Id]) 
        ON DELETE CASCADE,
    
    CONSTRAINT [UQ_SessionParticipants_SessionId_ParticipantId] 
        UNIQUE ([SessionId], [ParticipantId])
);

GO
-- Index for better query performance
CREATE NONCLUSTERED INDEX [IX_SessionParticipants_SessionId] 
    ON [dbo].[SessionParticipants] ([SessionId]);

GO
CREATE NONCLUSTERED INDEX [IX_SessionParticipants_ParticipantId] 
    ON [dbo].[SessionParticipants] ([ParticipantId]);
