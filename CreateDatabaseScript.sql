CREATE DATABASE [LibraryManagementDB];
GO

USE [LibraryManagementDB];
GO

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

CREATE TABLE [Books] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Author] nvarchar(100) NOT NULL,
    [Category] nvarchar(100) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Members] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [StudentCode] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Members] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [BorrowTickets] (
    [Id] int NOT NULL IDENTITY,
    [BookId] int NOT NULL,
    [MemberId] int NOT NULL,
    [BorrowDate] datetime2 NOT NULL,
    [ReturnDate] datetime2 NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_BorrowTickets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BorrowTickets_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_BorrowTickets_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([Id]) ON DELETE NO ACTION
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author', N'Category', N'IsAvailable', N'Title') AND [object_id] = OBJECT_ID(N'[Books]'))
    SET IDENTITY_INSERT [Books] ON;
INSERT INTO [Books] ([Id], [Author], [Category], [IsAvailable], [Title])
VALUES (1, N'Nguyễn Văn Tèo', N'CNTT', CAST(1 AS bit), N'Lập trình C# cơ bản'),
(2, N'Trần Thị Lan', N'Kinh Tế', CAST(1 AS bit), N'Kinh tế vi mô'),
(3, N'Lê Văn Minh', N'Toán học', CAST(1 AS bit), N'Toán cao cấp');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author', N'Category', N'IsAvailable', N'Title') AND [object_id] = OBJECT_ID(N'[Books]'))
    SET IDENTITY_INSERT [Books] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'StudentCode') AND [object_id] = OBJECT_ID(N'[Members]'))
    SET IDENTITY_INSERT [Members] ON;
INSERT INTO [Members] ([Id], [Name], [StudentCode])
VALUES (1, N'Nguyễn Văn A', N'SV001'),
(2, N'Trần Thị B', N'SV002');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'StudentCode') AND [object_id] = OBJECT_ID(N'[Members]'))
    SET IDENTITY_INSERT [Members] OFF;
GO

CREATE INDEX [IX_BorrowTickets_BookId] ON [BorrowTickets] ([BookId]);
GO

CREATE INDEX [IX_BorrowTickets_MemberId] ON [BorrowTickets] ([MemberId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260629180127_InitialCreate', N'8.0.26');
GO

COMMIT;
GO

