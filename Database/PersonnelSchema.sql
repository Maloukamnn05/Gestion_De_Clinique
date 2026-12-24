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

IF OBJECT_ID(N'dbo.StaffProfiles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StaffProfiles
    (
        Id            int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StaffProfiles PRIMARY KEY,
        UserId        nvarchar(450) NOT NULL,
        FirstName     nvarchar(80) NOT NULL,
        LastName      nvarchar(80) NOT NULL,
        JoinedAt      date NOT NULL,
        ContractType  nvarchar(30) NOT NULL,
        Specialty     nvarchar(120) NULL,
        DoctorId      int NULL,
        IsActive      bit NOT NULL CONSTRAINT DF_StaffProfiles_IsActive DEFAULT 1,
        CONSTRAINT FK_StaffProfiles_AspNetUsers_UserId FOREIGN KEY (UserId)
            REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT FK_StaffProfiles_Doctors_DoctorId FOREIGN KEY (DoctorId)
            REFERENCES dbo.Doctors(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.StaffProfiles') AND name = N'IX_StaffProfiles_UserId')
    CREATE UNIQUE INDEX IX_StaffProfiles_UserId ON dbo.StaffProfiles(UserId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.StaffProfiles') AND name = N'IX_StaffProfiles_DoctorId')
    CREATE UNIQUE INDEX IX_StaffProfiles_DoctorId ON dbo.StaffProfiles(DoctorId) WHERE DoctorId IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.AttendanceRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AttendanceRecords
    (
        Id              int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AttendanceRecords PRIMARY KEY,
        StaffProfileId  int NOT NULL,
        AttendanceDate  date NOT NULL,
        CheckIn         time(7) NULL,
        CheckOut        time(7) NULL,
        Status          nvarchar(20) NOT NULL CONSTRAINT DF_AttendanceRecords_Status DEFAULT N'Present',
        Note            nvarchar(400) NULL,
        CONSTRAINT FK_AttendanceRecords_StaffProfiles_StaffProfileId FOREIGN KEY (StaffProfileId)
            REFERENCES dbo.StaffProfiles(Id) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AttendanceRecords') AND name = N'IX_AttendanceRecords_StaffProfileId_AttendanceDate')
    CREATE UNIQUE INDEX IX_AttendanceRecords_StaffProfileId_AttendanceDate
        ON dbo.AttendanceRecords(StaffProfileId, AttendanceDate);
GO

DECLARE @AssistantRole nvarchar(256) = N'Assistant m' + NCHAR(233) + N'dical';
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = UPPER(@AssistantRole))
    INSERT dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (CONVERT(nvarchar(36), NEWID()), @AssistantRole, UPPER(@AssistantRole), CONVERT(nvarchar(36), NEWID()));
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version = N'003_PersonnelSchema')
    INSERT dbo.DatabaseMigrations (Version, Description) VALUES (N'003_PersonnelSchema', N'Staff profiles, assistant role and attendance records');
GO
