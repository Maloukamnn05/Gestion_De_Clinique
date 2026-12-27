SET NOCOUNT ON;
IF DB_NAME() <> N'GestionCliniqueDb' THROW 50031, 'Wrong test database', 1;
IF (SELECT COUNT(*) FROM dbo.AspNetUsers WHERE Id=N'ci-user-1')<>1 THROW 50032, 'User changed', 1;
IF (SELECT COUNT(*) FROM dbo.Patients WHERE FirstName=N'CI')<>1 THROW 50033, 'Patient changed', 1;
IF (SELECT COUNT(*) FROM dbo.Doctors WHERE FirstName=N'CI')<>1 THROW 50034, 'Doctor changed', 1;
IF (SELECT COUNT(*) FROM dbo.StaffProfiles WHERE UserId=N'ci-user-1')<>1 THROW 50035, 'Staff changed', 1;
IF (SELECT COUNT(*) FROM dbo.Appointments WHERE Reason=N'Test fictif')<>1 THROW 50036, 'Appointment changed', 1;
IF (SELECT COUNT(*) FROM dbo.ServiceWorkItems WHERE Id=1 AND Label=N'Conserver')<>1 THROW 50037, 'Local task table changed', 1;
IF (SELECT COUNT(*) FROM dbo.PatientAccessLinks WHERE Id=1 AND Label=N'Conserver')<>1 THROW 50038, 'Local portal table changed', 1;
IF (SELECT COUNT(*) FROM dbo.ClinicPoles)<>5 THROW 50039, 'Pole catalogue wrong', 1;
IF (SELECT COUNT(*) FROM dbo.ClinicPoleRoles)<>6 THROW 50040, 'Role catalogue wrong', 1;
IF (SELECT COUNT(*) FROM dbo.ClinicNotifications WHERE UserId=N'ci-user-1')<>1 THROW 50041, 'Welcome notification duplicated', 1;
IF (SELECT COUNT(*) FROM dbo.DatabaseMigrations WHERE Version=N'20261224_PolesAndOperations')<>1 THROW 50042, 'Migration marker wrong', 1;
SELECT N'OK: migration rejouee, catalogue complet et donnees historiques intactes' AS Resultat;

IF (SELECT COUNT(*) FROM dbo.AspNetRoles)<>6 THROW 50043, 'Identity role catalogue wrong', 1;
IF (SELECT COUNT(*) FROM dbo.DatabaseMigrations WHERE Version=N'20261227_SixRoles')<>1 THROW 50044, 'Role migration marker wrong', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId
    WHERE ur.UserId=N'ci-secretary' AND r.Name=N'Secrétaire d''accueil') THROW 50045, 'Secretary mapping failed', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId
    WHERE ur.UserId=N'ci-nurse' AND r.Name=N'Infirmière') THROW 50046, 'Nurse mapping failed', 1;
IF EXISTS (SELECT 1 FROM dbo.AspNetUserRoles WHERE UserId IN (N'ci-patient',N'ci-assistant',N'ci-ambiguous')) THROW 50047, 'Archived roles survived', 1;
IF (SELECT COUNT(*) FROM dbo.AspNetUsers WHERE Id IN (N'ci-patient',N'ci-assistant',N'ci-ambiguous')
    AND LockoutEnabled=1 AND LockoutEnd>SYSUTCDATETIME() AND SecurityStamp<>N'old-stamp')<>3 THROW 50048, 'Historical accounts not archived safely', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles WHERE UserId=N'ci-admin' AND RoleId=N'role-administrateur') THROW 50049, 'Administrator lost', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.StaffProfiles WHERE UserId=N'ci-user-1' AND IsActive=1) THROW 50050, 'Valid doctor archived', 1;
SELECT N'OK: six roles et anciennes identites neutralisees, sans suppression des historiques' AS Resultat;
