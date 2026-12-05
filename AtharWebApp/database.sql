IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Opportunities] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(100) NOT NULL,
    [Organization] nvarchar(100) NOT NULL,
    [City] nvarchar(50) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Hours] int NOT NULL,
    [Seats] int NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_Opportunities] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Volunteers] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(40) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Phone] nvarchar(10) NOT NULL,
    [City] nvarchar(50) NOT NULL,
    [Interest] nvarchar(30) NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Volunteers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Registrations] (
    [Id] int NOT NULL IDENTITY,
    [VolunteerId] int NOT NULL,
    [OpportunityId] int NOT NULL,
    [RegisteredAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Registrations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Registrations_Opportunities_OpportunityId] FOREIGN KEY ([OpportunityId]) REFERENCES [Opportunities] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Registrations_Volunteers_VolunteerId] FOREIGN KEY ([VolunteerId]) REFERENCES [Volunteers] ([Id]) ON DELETE CASCADE
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'City', N'Date', N'Description', N'Hours', N'Organization', N'Seats', N'Title') AND [object_id] = OBJECT_ID(N'[Opportunities]'))
    SET IDENTITY_INSERT [Opportunities] ON;
INSERT INTO [Opportunities] ([Id], [City], [Date], [Description], [Hours], [Organization], [Seats], [Title])
VALUES (1, N'Jeddah', '2026-12-20T00:00:00.0000000', N'Pack and hand out hot meals to families before sunset.', 3, N'Al-Birr Association', 5, N'Distribute iftar meals'),
(2, N'Jeddah', '2026-12-22T00:00:00.0000000', N'Collect plastic and litter along the Corniche beach.', 4, N'Our Environment Team', 8, N'Beach clean-up'),
(3, N'Makkah', '2026-12-25T00:00:00.0000000', N'Read stories with children aged 6 to 9 and help them practise letters.', 2, N'Neighborhood Library', 3, N'Teach reading to children'),
(4, N'Riyadh', '2026-12-28T00:00:00.0000000', N'Set up stands, sort donated books and welcome visitors.', 5, N'Insan Association', 6, N'Organize the charity book fair'),
(5, N'Makkah', '2027-01-03T00:00:00.0000000', N'Accompany elderly residents to their clinic appointments.', 3, N'Care Home', 2, N'Help seniors with appointments'),
(6, N'Remote', '2027-01-06T00:00:00.0000000', N'Create social media posts that encourage people to volunteer.', 2, N'Insan Association', 10, N'Design awareness posts'),
(7, N'Remote', '2027-01-10T00:00:00.0000000', N'Help the charity''s staff use the Athar platform and answer volunteer questions.', 4, N'Al-Birr Association', 4, N'Tech support for the platform');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'City', N'Date', N'Description', N'Hours', N'Organization', N'Seats', N'Title') AND [object_id] = OBJECT_ID(N'[Opportunities]'))
    SET IDENTITY_INSERT [Opportunities] OFF;
GO

CREATE INDEX [IX_Registrations_OpportunityId] ON [Registrations] ([OpportunityId]);
GO

CREATE UNIQUE INDEX [IX_Registrations_VolunteerId_OpportunityId] ON [Registrations] ([VolunteerId], [OpportunityId]);
GO

CREATE UNIQUE INDEX [IX_Volunteers_Email] ON [Volunteers] ([Email]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120093000_InitialCreate', N'8.0.11');
GO

COMMIT;
GO

