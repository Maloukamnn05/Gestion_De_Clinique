IF DB_ID(N'GestionCliniqueDb') IS NULL
BEGIN
    CREATE DATABASE [GestionCliniqueDb];
END;
GO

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

IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients
    (
        Id           int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
        FirstName    nvarchar(80) NOT NULL,
        LastName     nvarchar(80) NOT NULL,
        BirthDate    date NULL,
        Phone        nvarchar(30) NULL,
        Email        nvarchar(254) NULL,
        Address      nvarchar(250) NULL,
        AdministrativeNotes nvarchar(1000) NULL,
        CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_Patients_CreatedAtUtc DEFAULT (SYSUTCDATETIME())
    );
    CREATE INDEX IX_Patients_LastName_FirstName ON dbo.Patients(LastName, FirstName);
END;
GO

IF COL_LENGTH(N'dbo.Patients', N'AdministrativeNotes') IS NULL
    ALTER TABLE dbo.Patients ADD AdministrativeNotes nvarchar(1000) NULL;
GO

IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors
    (
        Id        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
        FirstName nvarchar(80) NOT NULL,
        LastName  nvarchar(80) NOT NULL,
        Specialty nvarchar(100) NOT NULL,
        Phone     nvarchar(30) NULL,
        Email     nvarchar(254) NULL,
        IsActive  bit NOT NULL CONSTRAINT DF_Doctors_IsActive DEFAULT 1
    );
    CREATE INDEX IX_Doctors_LastName_FirstName ON dbo.Doctors(LastName, FirstName);
END;
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments
    (
        Id        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
        PatientId int NOT NULL,
        DoctorId  int NOT NULL,
        StartsAt  datetime2(7) NOT NULL,
        Reason    nvarchar(250) NOT NULL,
        Status    nvarchar(20) NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT N'Planned',
        CONSTRAINT FK_Appointments_Patients FOREIGN KEY (PatientId)
            REFERENCES dbo.Patients(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorId)
            REFERENCES dbo.Doctors(Id) ON DELETE NO ACTION,
        CONSTRAINT CK_Appointments_Status CHECK
            (Status IN (N'Planned', N'Confirmed', N'Completed', N'Cancelled', N'Missed'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Appointments') AND name = N'UX_Appointments_Doctor_StartsAt_Active')
BEGIN
    CREATE UNIQUE INDEX UX_Appointments_Doctor_StartsAt_Active
        ON dbo.Appointments(DoctorId, StartsAt)
        WHERE Status <> N'Cancelled' AND Status <> N'Missed';
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Appointments') AND name = N'IX_Appointments_Patient_StartsAt')
BEGIN
    CREATE INDEX IX_Appointments_Patient_StartsAt
        ON dbo.Appointments(PatientId, StartsAt);
END;
GO

IF OBJECT_ID(N'dbo.Consultations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Consultations
    (
        Id            int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Consultations PRIMARY KEY,
        AppointmentId int NOT NULL,
        Observations  nvarchar(2000) NULL,
        Diagnosis     nvarchar(2000) NULL,
        CreatedAtUtc  datetime2(7) NOT NULL CONSTRAINT DF_Consultations_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Consultations_Appointments FOREIGN KEY (AppointmentId)
            REFERENCES dbo.Appointments(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_Consultations_AppointmentId UNIQUE (AppointmentId)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version = N'001_InitialSchema')
    INSERT dbo.DatabaseMigrations (Version, Description) VALUES (N'001_InitialSchema', N'Initial clinic entities and scheduling constraints');
GO
