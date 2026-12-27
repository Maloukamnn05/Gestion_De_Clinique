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

-- Legacy role fixture: equivalent secretary is migrated, unrelated and multi-role
-- accounts are archived, valid administrator and doctor remain accessible.
INSERT dbo.AspNetRoles(Id,Name,NormalizedName,ConcurrencyStamp)
VALUES (N'ci-old-secretary',N'Secrétaire',N'SECRÉTAIRE',N'ci'),
       (N'ci-old-nurse',N'Infirmier',N'INFIRMIER',N'ci'),
       (N'ci-old-patient',N'Patient',N'PATIENT',N'ci'),
       (N'ci-old-assistant',N'Assistant médical',N'ASSISTANT MÉDICAL',N'ci');
INSERT dbo.AspNetUsers(Id,UserName,NormalizedUserName,Email,NormalizedEmail,EmailConfirmed,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnabled,AccessFailedCount,DisplayName,MustChangePassword,SecurityStamp)
SELECT Id,Id,UPPER(Id),Id+N'@example.test',UPPER(Id)+N'@EXAMPLE.TEST',1,0,0,1,0,Id,0,N'old-stamp'
FROM (VALUES(N'ci-secretary'),(N'ci-nurse'),(N'ci-patient'),(N'ci-assistant'),(N'ci-admin'),(N'ci-ambiguous')) x(Id);
INSERT dbo.AspNetUserRoles(UserId,RoleId) VALUES
    (N'ci-user-1',N'role-medecin'),(N'ci-admin',N'role-administrateur'),
    (N'ci-secretary',N'ci-old-secretary'),(N'ci-nurse',N'ci-old-nurse'),
    (N'ci-patient',N'ci-old-patient'),(N'ci-assistant',N'ci-old-assistant'),
    (N'ci-ambiguous',N'role-medecin'),(N'ci-ambiguous',N'role-comptable');
