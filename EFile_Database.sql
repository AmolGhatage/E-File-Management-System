USE [master];
GO

IF DB_ID(N'EFileFinancialAuditDB') IS NULL
BEGIN
    CREATE DATABASE [EFileFinancialAuditDB];
END
GO

USE [EFileFinancialAuditDB];
GO

CREATE TABLE [dbo].[Customers]
(
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [CompanyName] NVARCHAR(MAX) NOT NULL,
    [ContactPerson] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(MAX) NOT NULL,
    [PhoneNumber] NVARCHAR(MAX) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [CreatedBy] NVARCHAR(MAX) NULL,
    [ModifiedOn] DATETIME2 NULL,
    [ModifiedBy] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NOT NULL
);
GO

CREATE TABLE [dbo].[Roles]
(
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(MAX) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [CreatedBy] NVARCHAR(MAX) NULL,
    [ModifiedOn] DATETIME2 NULL,
    [ModifiedBy] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NOT NULL
);
GO

CREATE TABLE [dbo].[Teams]
(
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TeamName] NVARCHAR(MAX) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [CreatedBy] NVARCHAR(MAX) NULL,
    [ModifiedOn] DATETIME2 NULL,
    [ModifiedBy] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NOT NULL
);
GO

CREATE TABLE [dbo].[Audits]
(
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [AuditName] NVARCHAR(MAX) NOT NULL,
    [AuditDate] DATETIME2 NOT NULL,
    [Status] NVARCHAR(MAX) NOT NULL,
    [CustomerId] UNIQUEIDENTIFIER NOT NULL,
    [TeamId] UNIQUEIDENTIFIER NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [CreatedBy] NVARCHAR(MAX) NULL,
    [ModifiedOn] DATETIME2 NULL,
    [ModifiedBy] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NOT NULL,

    CONSTRAINT [FK_Audits_Customers_CustomerId]
        FOREIGN KEY ([CustomerId])
        REFERENCES [dbo].[Customers]([Id])
        ON DELETE CASCADE,

    CONSTRAINT [FK_Audits_Teams_TeamId]
        FOREIGN KEY ([TeamId])
        REFERENCES [dbo].[Teams]([Id])
        ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Audits_CustomerId]
ON [dbo].[Audits]([CustomerId]);

CREATE INDEX [IX_Audits_TeamId]
ON [dbo].[Audits]([TeamId]);
GO

CREATE TABLE [dbo].[Users]
(
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [FirstName] NVARCHAR(MAX) NOT NULL,
    [LastName] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(MAX) NOT NULL,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [IsActive] BIT NOT NULL,
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    [TeamId] UNIQUEIDENTIFIER NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [CreatedBy] NVARCHAR(MAX) NULL,
    [ModifiedOn] DATETIME2 NULL,
    [ModifiedBy] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NOT NULL,

    CONSTRAINT [FK_Users_Roles_RoleId]
        FOREIGN KEY ([RoleId])
        REFERENCES [dbo].[Roles]([Id])
        ON DELETE CASCADE,

    CONSTRAINT [FK_Users_Teams_TeamId]
        FOREIGN KEY ([TeamId])
        REFERENCES [dbo].[Teams]([Id])
        ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Users_RoleId]
ON [dbo].[Users]([RoleId]);

CREATE INDEX [IX_Users_TeamId]
ON [dbo].[Users]([TeamId]);
GO

CREATE TABLE [dbo].[__EFMigrationsHistory]
(
    [MigrationId] NVARCHAR(150) NOT NULL PRIMARY KEY,
    [ProductVersion] NVARCHAR(32) NOT NULL
);
GO

INSERT INTO [dbo].[__EFMigrationsHistory]
    ([MigrationId], [ProductVersion])
VALUES
    (N'20260707145620_InitialCreate', N'8.0.18');
GO

-- Default Admin Role
INSERT INTO [dbo].[Roles]
(
    [Id], [Name], [Description],
    [CreatedOn], [IsDeleted]
)
VALUES
(
    '11111111-1111-1111-1111-111111111111',
    N'Admin',
    N'System Administrator',
    GETDATE(),
    0
);
GO

-- Default Team
INSERT INTO [dbo].[Teams]
(
    [Id], [TeamName], [Description],
    [CreatedOn], [IsDeleted]
)
VALUES
(
    '22222222-2222-2222-2222-222222222222',
    N'Default Team',
    N'Default Team',
    GETDATE(),
    0
);
GO