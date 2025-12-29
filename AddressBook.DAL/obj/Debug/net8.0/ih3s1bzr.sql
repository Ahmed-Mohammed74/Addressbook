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

CREATE TABLE [Departments] (
    [DepartmentId] int NOT NULL IDENTITY,
    [DepartmentName] nvarchar(100) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId])
);
GO

CREATE TABLE [JobTitles] (
    [JobTitleId] int NOT NULL IDENTITY,
    [TitleName] nvarchar(100) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_JobTitles] PRIMARY KEY ([JobTitleId])
);
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Username] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);
GO

CREATE TABLE [Contacts] (
    [ContactId] int NOT NULL IDENTITY,
    [FullName] nvarchar(150) NOT NULL,
    [JobTitleId] int NOT NULL,
    [DepartmentId] int NOT NULL,
    [MobileNumber] nvarchar(20) NOT NULL,
    [DateOfBirth] datetime2 NOT NULL,
    [Address] nvarchar(500) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PhotoPath] nvarchar(255) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Contacts] PRIMARY KEY ([ContactId]),
    CONSTRAINT [FK_Contacts_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([DepartmentId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Contacts_JobTitles_JobTitleId] FOREIGN KEY ([JobTitleId]) REFERENCES [JobTitles] ([JobTitleId]) ON DELETE NO ACTION
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DepartmentId', N'CreatedDate', N'DepartmentName', N'IsActive') AND [object_id] = OBJECT_ID(N'[Departments]'))
    SET IDENTITY_INSERT [Departments] ON;
INSERT INTO [Departments] ([DepartmentId], [CreatedDate], [DepartmentName], [IsActive])
VALUES (1, '2025-12-13T06:53:54.6719612+02:00', N'IT', CAST(1 AS bit)),
(2, '2025-12-13T06:53:54.6719620+02:00', N'HR', CAST(1 AS bit)),
(3, '2025-12-13T06:53:54.6719626+02:00', N'Finance', CAST(1 AS bit)),
(4, '2025-12-13T06:53:54.6719633+02:00', N'Marketing', CAST(1 AS bit));
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DepartmentId', N'CreatedDate', N'DepartmentName', N'IsActive') AND [object_id] = OBJECT_ID(N'[Departments]'))
    SET IDENTITY_INSERT [Departments] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'JobTitleId', N'CreatedDate', N'IsActive', N'TitleName') AND [object_id] = OBJECT_ID(N'[JobTitles]'))
    SET IDENTITY_INSERT [JobTitles] ON;
INSERT INTO [JobTitles] ([JobTitleId], [CreatedDate], [IsActive], [TitleName])
VALUES (1, '2025-12-13T06:53:54.6719722+02:00', CAST(1 AS bit), N'Software Engineer'),
(2, '2025-12-13T06:53:54.6719729+02:00', CAST(1 AS bit), N'Senior Developer'),
(3, '2025-12-13T06:53:54.6719735+02:00', CAST(1 AS bit), N'HR Manager'),
(4, '2025-12-13T06:53:54.6719742+02:00', CAST(1 AS bit), N'Accountant'),
(5, '2025-12-13T06:53:54.6719748+02:00', CAST(1 AS bit), N'Marketing Specialist');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'JobTitleId', N'CreatedDate', N'IsActive', N'TitleName') AND [object_id] = OBJECT_ID(N'[JobTitles]'))
    SET IDENTITY_INSERT [JobTitles] OFF;
GO

CREATE INDEX [IX_Contacts_DepartmentId] ON [Contacts] ([DepartmentId]);
GO

CREATE INDEX [IX_Contacts_JobTitleId] ON [Contacts] ([JobTitleId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213045356_init', N'8.0.0');
GO

COMMIT;
GO

