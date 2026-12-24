USE [GestionCliniqueDb];
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
    THROW 51001, 'Run InitialSchema.sql before this patient-profile migration.', 1;
GO

IF COL_LENGTH(N'dbo.Patients', N'AdministrativeNotes') IS NULL
    ALTER TABLE dbo.Patients ADD AdministrativeNotes nvarchar(1000) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version = N'004_PatientAdministrativeNotes')
    INSERT dbo.DatabaseMigrations (Version, Description) VALUES (N'004_PatientAdministrativeNotes', N'Adds administrative-only notes to patient records');
GO
