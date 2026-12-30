-- قاعدة بيانات حمولة. شغّل الملف كامل من SSMS (أو sqlcmd -I).
-- الموقع بيعمل نفس الجداول لحاله أول تشغيل، فهاد الملف للاطلاع أو للتشغيل اليدوي.
IF DB_ID(N'Hamoola') IS NULL CREATE DATABASE [Hamoola];
GO
USE [Hamoola];
GO
SET QUOTED_IDENTIFIER ON;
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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [City] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Companies] (
        [UserId] int NOT NULL,
        [CompanyName] nvarchar(150) NOT NULL,
        [CommercialReg] nvarchar(30) NOT NULL,
        [GoodsTypes] nvarchar(300) NOT NULL,
        [Destinations] nvarchar(200) NOT NULL,
        [NeedsCooling] bit NOT NULL,
        [MonthlyVolume] nvarchar(20) NOT NULL,
        [LoadingLocation] nvarchar(200) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Companies_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Documents] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Type] int NOT NULL,
        [StoredName] nvarchar(80) NOT NULL,
        [OriginalName] nvarchar(200) NOT NULL,
        [ContentType] nvarchar(60) NOT NULL,
        [Status] int NOT NULL,
        [RejectReason] nvarchar(300) NULL,
        [UploadedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Documents_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Drivers] (
        [UserId] int NOT NULL,
        [NationalId] nvarchar(10) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Drivers] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Drivers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Text] nvarchar(300) NOT NULL,
        [Link] nvarchar(200) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [UserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Loads] (
        [Id] int NOT NULL IDENTITY,
        [CompanyId] int NOT NULL,
        [FromCity] nvarchar(80) NOT NULL,
        [ToCity] nvarchar(80) NOT NULL,
        [Region] int NOT NULL,
        [BorderCrossing] nvarchar(60) NULL,
        [DistanceKm] int NOT NULL,
        [Goods] nvarchar(100) NOT NULL,
        [Tons] decimal(6,2) NOT NULL,
        [TruckType] int NOT NULL,
        [LoadDate] date NOT NULL,
        [PriceMin] decimal(10,2) NOT NULL,
        [PriceMax] decimal(10,2) NOT NULL,
        [Notes] nvarchar(400) NULL,
        [Status] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Loads] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Loads_Price] CHECK ([PriceMin] > 0 AND [PriceMax] >= [PriceMin]),
        CONSTRAINT [CK_Loads_Tons] CHECK ([Tons] > 0),
        CONSTRAINT [FK_Loads_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([UserId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Trucks] (
        [Id] int NOT NULL IDENTITY,
        [DriverId] int NOT NULL,
        [Type] int NOT NULL,
        [Make] nvarchar(40) NOT NULL,
        [Model] nvarchar(60) NOT NULL,
        [Year] int NOT NULL,
        [MaxTons] decimal(6,2) NOT NULL,
        [Plate] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Trucks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Trucks_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([UserId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Bids] (
        [Id] int NOT NULL IDENTITY,
        [LoadId] int NOT NULL,
        [DriverId] int NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [Note] nvarchar(120) NULL,
        [Status] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Bids] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Bids_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_Bids_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bids_Loads_LoadId] FOREIGN KEY ([LoadId]) REFERENCES [Loads] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE TABLE [Trips] (
        [Id] int NOT NULL IDENTITY,
        [LoadId] int NOT NULL,
        [DriverId] int NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [Stage] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [DeliveredAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Trips] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Trips_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Trips_Loads_LoadId] FOREIGN KEY ([LoadId]) REFERENCES [Loads] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bids_DriverId] ON [Bids] ([DriverId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Bids_LoadId_DriverId] ON [Bids] ([LoadId], [DriverId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Companies_CommercialReg] ON [Companies] ([CommercialReg]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Documents_UserId_Type] ON [Documents] ([UserId], [Type]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Drivers_NationalId] ON [Drivers] ([NationalId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loads_CompanyId] ON [Loads] ([CompanyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loads_Status_LoadDate] ON [Loads] ([Status], [LoadDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_CreatedAt] ON [Notifications] ([UserId], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Trips_LoadId] ON [Trips] ([LoadId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Trips_OneActivePerDriver] ON [Trips] ([DriverId]) WHERE [Stage] >= 1 AND [Stage] <= 3');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Trucks_DriverId] ON [Trucks] ([DriverId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Trucks_Plate] ON [Trucks] ([Plate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230000915_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230000915_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

