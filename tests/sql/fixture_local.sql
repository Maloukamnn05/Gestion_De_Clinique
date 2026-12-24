SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
IF DB_NAME() <> N'GestionCliniqueDb' THROW 50020, 'Wrong test database', 1;
INSERT dbo.AspNetUsers(Id,UserName,NormalizedUserName,Email,NormalizedEmail,EmailConfirmed,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnabled,AccessFailedCount,DisplayName,MustChangePassword)
VALUES(N'ci-user-1',N'ci@example.test',N'CI@EXAMPLE.TEST',N'ci@example.test',N'CI@EXAMPLE.TEST',1,0,0,0,0,N'Utilisateur fictif CI',0);
INSERT dbo.Patients(FirstName,LastName) VALUES(N'CI',N'Patient fictif');
INSERT dbo.Doctors(FirstName,LastName,Specialty) VALUES(N'CI',N'Medecin fictif',N'Test');
INSERT dbo.StaffProfiles(UserId,FirstName,LastName,JoinedAt,ContractType,DoctorId)
VALUES(N'ci-user-1',N'CI',N'Medecin fictif',CONVERT(date,GETDATE()),N'CDI',(SELECT Id FROM dbo.Doctors WHERE FirstName=N'CI'));
INSERT dbo.Appointments(PatientId,DoctorId,StartsAt,Reason)
SELECT p.Id,d.Id,DATEADD(day,2,GETDATE()),N'Test fictif' FROM dbo.Patients p CROSS JOIN dbo.Doctors d WHERE p.FirstName=N'CI' AND d.FirstName=N'CI';
-- Simulate local-only structures which must remain untouched.
CREATE TABLE dbo.ServiceWorkItems (Id int PRIMARY KEY, Label nvarchar(50));
INSERT dbo.ServiceWorkItems VALUES(1,N'Conserver');
CREATE TABLE dbo.PatientAccessLinks (Id int PRIMARY KEY, Label nvarchar(50));
INSERT dbo.PatientAccessLinks VALUES(1,N'Conserver');
