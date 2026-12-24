USE [GestionCliniqueDb];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO

-- Jeu de démonstration entièrement fictif. Les adresses .test et téléphones
-- 06000000xx sont réservés à l'exemple et ne désignent pas de vraies personnes.
DECLARE @Patients TABLE
(
    Email nvarchar(254) NOT NULL PRIMARY KEY,
    FirstName nvarchar(80) NOT NULL,
    LastName nvarchar(80) NOT NULL,
    BirthDate date NOT NULL,
    Phone nvarchar(30) NOT NULL,
    City nvarchar(250) NOT NULL
);

INSERT INTO @Patients (Email, FirstName, LastName, BirthDate, Phone, City)
VALUES
 (N'lina.elamrani@example.test', N'Lina', N'El Amrani', '1994-03-16', N'0600000001', N'Casablanca'),
 (N'adam.berrada@example.test', N'Adam', N'Berrada', '1987-11-08', N'0600000002', N'Rabat'),
 (N'salma.benali@example.test', N'Salma', N'Benali', '2000-05-24', N'0600000003', N'Casablanca'),
 (N'youssef.tazi@example.test', N'Youssef', N'Tazi', '1976-09-02', N'0600000004', N'Mohammedia'),
 (N'imane.alaoui@example.test', N'Imane', N'Alaoui', '1991-01-30', N'0600000005', N'Rabat'),
 (N'omar.chraibi@example.test', N'Omar', N'Chraibi', '1968-07-12', N'0600000006', N'Casablanca'),
 (N'aya.bennani@example.test', N'Aya', N'Bennani', '2003-02-19', N'0600000007', N'El Jadida'),
 (N'mehdi.fassi@example.test', N'Mehdi', N'Fassi', '1983-12-05', N'0600000008', N'Rabat'),
 (N'sara.mansouri@example.test', N'Sara', N'Mansouri', '1997-06-27', N'0600000009', N'Casablanca'),
 (N'hamza.idrissi@example.test', N'Hamza', N'Idrissi', '1972-04-10', N'0600000010', N'Settat'),
 (N'ghita.lahlou@example.test', N'Ghita', N'Lahlou', '1989-08-21', N'0600000011', N'Rabat'),
 (N'amine.rami@example.test', N'Amine', N'Rami', '2001-10-14', N'0600000012', N'Casablanca');

BEGIN TRANSACTION;

INSERT INTO dbo.Patients (FirstName, LastName, BirthDate, Phone, Email, Address, AdministrativeNotes)
SELECT sample.FirstName, sample.LastName, sample.BirthDate, sample.Phone, sample.Email, sample.City,
       N'Dossier fictif de démonstration — ne contient aucune donnée médicale réelle.'
FROM @Patients AS sample
WHERE NOT EXISTS (SELECT 1 FROM dbo.Patients AS existing WHERE existing.Email = sample.Email);

DECLARE @DoctorA int;
DECLARE @DoctorB int;
SELECT TOP (1) @DoctorA = profile.DoctorId
FROM dbo.StaffProfiles AS profile
JOIN dbo.Doctors AS doctor ON doctor.Id = profile.DoctorId AND doctor.IsActive = 1
WHERE profile.IsActive = 1
ORDER BY profile.Id;

SELECT TOP (1) @DoctorB = profile.DoctorId
FROM dbo.StaffProfiles AS profile
JOIN dbo.Doctors AS doctor ON doctor.Id = profile.DoctorId AND doctor.IsActive = 1
WHERE profile.IsActive = 1 AND profile.DoctorId <> @DoctorA
ORDER BY profile.Id;

IF @DoctorA IS NULL
    SELECT TOP (1) @DoctorA = Id FROM dbo.Doctors WHERE IsActive = 1 ORDER BY Id;
IF @DoctorB IS NULL
    SET @DoctorB = @DoctorA;
IF @DoctorA IS NULL
    THROW 51002, 'Create at least one active doctor account/profile before applying DemoData.sql.', 1;

DECLARE @Schedule TABLE
(
    DemoKey nvarchar(30) NOT NULL PRIMARY KEY,
    PatientEmail nvarchar(254) NOT NULL,
    DoctorId int NOT NULL,
    DayOffset int NOT NULL,
    HourOfDay int NOT NULL,
    Status nvarchar(20) NOT NULL,
    Reason nvarchar(250) NOT NULL
);

INSERT INTO @Schedule (DemoKey, PatientEmail, DoctorId, DayOffset, HourOfDay, Status, Reason)
VALUES
 (N'DEMO-APPT-01', N'lina.elamrani@example.test', @DoctorA, -21, 10, N'Completed', N'DEMO · Visite de suivi fictive'),
 (N'DEMO-APPT-02', N'adam.berrada@example.test', @DoctorB, -14, 11, N'Completed', N'DEMO · Consultation exemple fictive'),
 (N'DEMO-APPT-03', N'salma.benali@example.test', @DoctorA, -7, 14, N'Completed', N'DEMO · Bilan pédagogique fictif'),
 (N'DEMO-APPT-04', N'youssef.tazi@example.test', @DoctorA, 1, 9, N'Confirmed', N'DEMO · Rendez-vous de suivi fictif'),
 (N'DEMO-APPT-05', N'imane.alaoui@example.test', @DoctorB, 1, 10, N'Planned', N'DEMO · Consultation de contrôle fictive'),
 (N'DEMO-APPT-06', N'omar.chraibi@example.test', @DoctorA, 2, 9, N'Planned', N'DEMO · Rendez-vous exemple fictif'),
 (N'DEMO-APPT-07', N'aya.bennani@example.test', @DoctorB, 3, 11, N'Confirmed', N'DEMO · Consultation de suivi fictive'),
 (N'DEMO-APPT-08', N'mehdi.fassi@example.test', @DoctorA, 4, 15, N'Planned', N'DEMO · Rendez-vous pédagogique fictif'),
 (N'DEMO-APPT-09', N'sara.mansouri@example.test', @DoctorB, 5, 10, N'Planned', N'DEMO · Contrôle fictif');

INSERT INTO dbo.Appointments (PatientId, DoctorId, StartsAt, Reason, Status)
SELECT patient.Id, schedule.DoctorId,
       DATEADD(HOUR, schedule.HourOfDay, CONVERT(datetime2, DATEADD(DAY, schedule.DayOffset, CONVERT(date, GETDATE())))),
       schedule.Reason, schedule.Status
FROM @Schedule AS schedule
JOIN dbo.Patients AS patient ON patient.Email = schedule.PatientEmail
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Appointments AS existing
    WHERE existing.PatientId = patient.Id AND existing.Reason = schedule.Reason
);

INSERT INTO dbo.Consultations (AppointmentId, Observations, Diagnosis, CreatedAtUtc)
SELECT appointment.Id,
       N'Compte rendu fictif réservé à la démonstration académique. Ne représente pas un examen réel.',
       N'Exemple pédagogique — aucune conclusion médicale réelle.',
       SYSUTCDATETIME()
FROM dbo.Appointments AS appointment
JOIN dbo.Patients AS patient ON patient.Id = appointment.PatientId
WHERE appointment.Reason LIKE N'DEMO · %'
  AND appointment.Status = N'Completed'
  AND NOT EXISTS (SELECT 1 FROM dbo.Consultations AS consultation WHERE consultation.AppointmentId = appointment.Id);

;WITH ActiveStaff AS
(
    SELECT profile.Id,
           ROW_NUMBER() OVER (ORDER BY profile.Id) AS RowNumber
    FROM dbo.StaffProfiles AS profile
    JOIN dbo.AspNetUsers AS userAccount ON userAccount.Id = profile.UserId
    WHERE profile.IsActive = 1
      AND (userAccount.LockoutEnd IS NULL OR userAccount.LockoutEnd <= SYSDATETIMEOFFSET())
)
INSERT INTO dbo.AttendanceRecords (StaffProfileId, AttendanceDate, CheckIn, CheckOut, Status, Note)
SELECT staff.Id, CONVERT(date, GETDATE()),
       CASE WHEN staff.RowNumber % 5 = 0 THEN NULL ELSE CONVERT(time, '08:55') END,
       NULL,
       CASE WHEN staff.RowNumber % 5 = 0 THEN N'Leave'
            WHEN staff.RowNumber % 4 = 0 THEN N'Late'
            ELSE N'Present' END,
       N'Pointage fictif de démonstration.'
FROM ActiveStaff AS staff
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.AttendanceRecords AS existing
    WHERE existing.StaffProfileId = staff.Id AND existing.AttendanceDate = CONVERT(date, GETDATE())
);

COMMIT TRANSACTION;
GO

SELECT N'Patients de démonstration' AS Jeu, COUNT(*) AS Nombre
FROM dbo.Patients WHERE Email LIKE N'%@example.test'
UNION ALL
SELECT N'Rendez-vous de démonstration', COUNT(*)
FROM dbo.Appointments WHERE Reason LIKE N'DEMO · %'
UNION ALL
SELECT N'Pointages fictifs du jour', COUNT(*)
FROM dbo.AttendanceRecords WHERE AttendanceDate = CONVERT(date, GETDATE()) AND Note = N'Pointage fictif de démonstration.';
GO
