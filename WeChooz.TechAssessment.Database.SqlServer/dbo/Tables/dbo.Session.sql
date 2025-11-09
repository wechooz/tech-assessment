CREATE TABLE [dbo].[Session]
(
    [Id] INT IDENTITY(1, 1) NOT NULL CONSTRAINT [PK_Session] PRIMARY KEY,
    [CourseId] INT NOT NULL,
    [TrainerId] INT NULL,
    [StartDate] DATETIME2 NOT NULL,
    [DurationHours] INT NOT NULL CONSTRAINT [CK_Session_DurationHours_Positive] CHECK ([DurationHours] > 0),
    [SeatsTotal] INT NOT NULL CONSTRAINT [CK_Session_SeatsTotal_NonNegative] CHECK ([SeatsTotal] >= 0),
    [SeatsTaken] INT NOT NULL CONSTRAINT [DF_Session_SeatsTaken] DEFAULT (0) CONSTRAINT [CK_Session_SeatsTaken_Range] CHECK ([SeatsTaken] >= 0 AND [SeatsTaken] <= [SeatsTotal]),
    [DeliveryMode] NVARCHAR(32) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Session_CreatedAt] DEFAULT SYSUTCDATETIME(),
    CONSTRAINT [FK_Session_Course] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Course] ([Id]),
    CONSTRAINT [FK_Session_Trainer] FOREIGN KEY ([TrainerId]) REFERENCES [dbo].[Trainer] ([Id])
);
GO

CREATE NONCLUSTERED INDEX [IX_Session_StartDate] ON [dbo].[Session] ([StartDate]);
GO

CREATE NONCLUSTERED INDEX [IX_Session_CourseId] ON [dbo].[Session] ([CourseId]);
GO
