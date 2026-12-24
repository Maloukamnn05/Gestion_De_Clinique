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

BEGIN TRANSACTION;

DELETE consultation
FROM dbo.Consultations AS consultation
JOIN dbo.Appointments AS appointment ON appointment.Id = consultation.AppointmentId
WHERE appointment.Reason LIKE N'DEMO · %';

DELETE FROM dbo.Appointments WHERE Reason LIKE N'DEMO · %';

DELETE patient
FROM dbo.Patients AS patient
WHERE patient.Email LIKE N'%@example.test'
  AND NOT EXISTS (SELECT 1 FROM dbo.Appointments AS appointment WHERE appointment.PatientId = patient.Id);

DELETE FROM dbo.AttendanceRecords
WHERE Note = N'Pointage fictif de démonstration.';

COMMIT TRANSACTION;
GO

SELECT N'Patients de démonstration restants' AS Jeu, COUNT(*) AS Nombre
FROM dbo.Patients WHERE Email LIKE N'%@example.test'
UNION ALL
SELECT N'Rendez-vous de démonstration restants', COUNT(*)
FROM dbo.Appointments WHERE Reason LIKE N'DEMO · %'
UNION ALL
SELECT N'Pointages de démonstration restants', COUNT(*)
FROM dbo.AttendanceRecords WHERE Note = N'Pointage fictif de démonstration.';
GO
