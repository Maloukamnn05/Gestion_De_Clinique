USE [GestionCliniqueDb];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.DatabaseMigrations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DatabaseMigrations
    (
        Version nvarchar(80) NOT NULL CONSTRAINT PK_DatabaseMigrations PRIMARY KEY,
        Description nvarchar(250) NOT NULL,
        AppliedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_DatabaseMigrations_AppliedAtUtc DEFAULT SYSUTCDATETIME()
    );
END;
GO

-- ASP.NET Core Identity tables for IdentityDbContext<...> with string keys.
IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetRoles
    (
        Id               nvarchar(450) NOT NULL CONSTRAINT PK_AspNetRoles PRIMARY KEY,
        Name             nvarchar(256) NULL,
        NormalizedName   nvarchar(256) NULL,
        ConcurrencyStamp nvarchar(max) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUsers
    (
        Id                   nvarchar(450) NOT NULL CONSTRAINT PK_AspNetUsers PRIMARY KEY,
        UserName             nvarchar(256) NULL,
        NormalizedUserName   nvarchar(256) NULL,
        Email                nvarchar(256) NULL,
        NormalizedEmail      nvarchar(256) NULL,
        EmailConfirmed       bit NOT NULL,
        PasswordHash         nvarchar(max) NULL,
        SecurityStamp        nvarchar(max) NULL,
        ConcurrencyStamp     nvarchar(max) NULL,
        PhoneNumber          nvarchar(max) NULL,
        PhoneNumberConfirmed bit NOT NULL,
        TwoFactorEnabled     bit NOT NULL,
        LockoutEnd           datetimeoffset(7) NULL,
        LockoutEnabled       bit NOT NULL,
        AccessFailedCount    int NOT NULL,
        DisplayName          nvarchar(160) NOT NULL CONSTRAINT DF_AspNetUsers_DisplayName DEFAULT N'',
        MustChangePassword   bit NOT NULL CONSTRAINT DF_AspNetUsers_MustChangePassword DEFAULT 0
    );
END;
GO

IF COL_LENGTH(N'dbo.AspNetUsers', N'DisplayName') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD DisplayName nvarchar(160) NOT NULL
        CONSTRAINT DF_AspNetUsers_DisplayName DEFAULT N'';
GO

IF COL_LENGTH(N'dbo.AspNetUsers', N'MustChangePassword') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD MustChangePassword bit NOT NULL
        CONSTRAINT DF_AspNetUsers_MustChangePassword DEFAULT 1;
GO

IF OBJECT_ID(N'dbo.AspNetRoleClaims', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetRoleClaims
    (
        Id         int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY,
        RoleId     nvarchar(450) NOT NULL,
        ClaimType  nvarchar(max) NULL,
        ClaimValue nvarchar(max) NULL,
        CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId
            FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.AspNetUserClaims', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserClaims
    (
        Id         int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AspNetUserClaims PRIMARY KEY,
        UserId     nvarchar(450) NOT NULL,
        ClaimType  nvarchar(max) NULL,
        ClaimValue nvarchar(max) NULL,
        CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId
            FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.AspNetUserLogins', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserLogins
    (
        LoginProvider       nvarchar(128) NOT NULL,
        ProviderKey         nvarchar(128) NOT NULL,
        ProviderDisplayName nvarchar(max) NULL,
        UserId              nvarchar(450) NOT NULL,
        CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey),
        CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId
            FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserRoles
    (
        UserId nvarchar(450) NOT NULL,
        RoleId nvarchar(450) NOT NULL,
        CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId),
        CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId
            FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE,
        CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId
            FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.AspNetUserTokens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserTokens
    (
        UserId        nvarchar(450) NOT NULL,
        LoginProvider nvarchar(128) NOT NULL,
        Name          nvarchar(128) NOT NULL,
        Value         nvarchar(max) NULL,
        CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name),
        CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId
            FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
END;
GO

-- Match the default ASP.NET Core Identity column lengths if this script was
-- applied from an earlier draft of the schema.
IF COL_LENGTH(N'dbo.AspNetUserLogins', N'LoginProvider') > 256
BEGIN
    ALTER TABLE dbo.AspNetUserLogins DROP CONSTRAINT PK_AspNetUserLogins;
    ALTER TABLE dbo.AspNetUserLogins ALTER COLUMN LoginProvider nvarchar(128) NOT NULL;
    ALTER TABLE dbo.AspNetUserLogins ALTER COLUMN ProviderKey nvarchar(128) NOT NULL;
    ALTER TABLE dbo.AspNetUserLogins ADD CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey);
END;
GO
IF COL_LENGTH(N'dbo.AspNetUserTokens', N'LoginProvider') > 256
BEGIN
    ALTER TABLE dbo.AspNetUserTokens DROP CONSTRAINT PK_AspNetUserTokens;
    ALTER TABLE dbo.AspNetUserTokens ALTER COLUMN LoginProvider nvarchar(128) NOT NULL;
    ALTER TABLE dbo.AspNetUserTokens ALTER COLUMN Name nvarchar(128) NOT NULL;
    ALTER TABLE dbo.AspNetUserTokens ADD CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetRoles') AND name = N'RoleNameIndex')
    CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles(NormalizedName) WHERE NormalizedName IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers') AND name = N'EmailIndex')
    CREATE INDEX EmailIndex ON dbo.AspNetUsers(NormalizedEmail);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers') AND name = N'UserNameIndex')
    CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers(NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetRoleClaims') AND name = N'IX_AspNetRoleClaims_RoleId')
    CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims(RoleId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUserClaims') AND name = N'IX_AspNetUserClaims_UserId')
    CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims(UserId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUserLogins') AND name = N'IX_AspNetUserLogins_UserId')
    CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins(UserId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUserRoles') AND name = N'IX_AspNetUserRoles_RoleId')
    CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles(RoleId);
GO

-- Seed only role names; use NCHAR to keep accents correct on sqlcmd clients
-- whose console code page is not UTF-8. User passwords are never seeded here.
DECLARE @SecretaryName nvarchar(256) = N'Secr' + NCHAR(233) + N'taire';
DECLARE @DoctorName nvarchar(256) = N'M' + NCHAR(233) + N'decin';
DECLARE @SecretaryRoleId nvarchar(450) = N'role-secretaire';
DECLARE @DoctorRoleId nvarchar(450) = N'role-medecin';
DECLARE @AdminRoleId nvarchar(450) = N'role-administrateur';

IF EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE Id = @SecretaryRoleId)
    UPDATE dbo.AspNetRoles SET Name = @SecretaryName, NormalizedName = UPPER(@SecretaryName) WHERE Id = @SecretaryRoleId;
ELSE
    INSERT dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@SecretaryRoleId, @SecretaryName, UPPER(@SecretaryName), CONVERT(nvarchar(36), NEWID()));

IF EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE Id = @DoctorRoleId)
    UPDATE dbo.AspNetRoles SET Name = @DoctorName, NormalizedName = UPPER(@DoctorName) WHERE Id = @DoctorRoleId;
ELSE
    INSERT dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@DoctorRoleId, @DoctorName, UPPER(@DoctorName), CONVERT(nvarchar(36), NEWID()));

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE Id = @AdminRoleId)
    INSERT dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@AdminRoleId, N'Administrateur', N'ADMINISTRATEUR', CONVERT(nvarchar(36), NEWID()));
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version = N'002_IdentitySchema')
    INSERT dbo.DatabaseMigrations (Version, Description) VALUES (N'002_IdentitySchema', N'ASP.NET Core Identity users, roles and claims');
GO
