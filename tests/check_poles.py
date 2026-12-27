"""Static structural checks. Does not replace compiling or SQL/MVC integration tests."""
from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
read = lambda p: (root / p).read_text(encoding="utf-8-sig")
catalog = read("Data/OperationCatalog.cs")
mapping = read("Data/OperationsMapping.cs")
migration = read("Database/Migrations/20261224_PolesAndOperations.sql")
roles = read("Data/ClinicRoles.cs")
role_values = dict(re.findall(r'public const string (\w+) = "([^"]+)";', roles))
poles = re.findall(r'new\("([a-z]+)", "[^"]+", "[^"]+", \[([^\]]+)\]\)', roles)
assert len(poles) == 5
all_roles = []
for code, members in poles:
    for role in re.findall(r'ClinicRoles\.(\w+)', members):
        all_roles.append(role)
        assert f"(N'{code}',N'{role_values[role].replace(chr(39), chr(39)*2)}')" in migration
assert len(all_roles) == len(set(all_roles)) == 6
modules = re.findall(r'new\("([a-z-]+)", "[^"]+", "[^"]+", typeof\((\w+)\)', catalog)
assert len(modules) == 13
for slug, entity in modules:
    table = re.search(rf'builder.Entity<{entity}>\(entity =>\s*\{{\s*entity.ToTable\("([^"]+)"\)', mapping).group(1)
    assert f'CREATE TABLE dbo.{table}' in migration
    assert f'class {entity}' in read("Models/Operations.cs")
for table in ("ClinicPoles", "ClinicPoleRoles", "ClinicNotifications", "PolePayments"):
    assert f"CREATE TABLE dbo.{table}" in migration
assert "DROP TABLE" not in migration.upper()
assert "BEGIN TRANSACTION" in migration and "ROLLBACK TRANSACTION" in migration
for view in ("Operations/Index", "Operations/Form", "Notifications/Index", "Profile/Index", "Poles/Index", "Statistics/Index", "Payments/Index"):
    assert (root / f"Views/{view}.cshtml").is_file()
nav = read("Views/Shared/_NavigationLinks.cshtml")
assert "m.CanRead(User)" in nav
assert "ValidateAntiForgeryToken" in read("Controllers/OperationsController.cs")
assert "UserId == UserId" in read("Controllers/NotificationsController.cs")
assert "ClinicPoles.IsValidSelection" in read("Controllers/AccountController.cs")
print("OK: 5 services, 6 profils, 13 modules typés, 17 tables supplémentaires, navigation et contrôles structuraux.")


# Local migration safety contract and runner.
preflight = read("Database/Migrations/20261224_Preflight_Local.sql")
contract = lambda s: s.split("-- BEGIN LOCAL SCHEMA CONTRACT",1)[1].split("-- END LOCAL SCHEMA CONTRACT",1)[0]
assert contract(preflight) == contract(migration)
assert "IF DB_NAME() <> N'GestionCliniqueDb'" in migration
assert "sp_getapplock" in migration
assert "[Procedure] nvarchar" in migration
runner = read("Database/ApplyLocalMigration.ps1")
assert runner.index("if (-not $Apply)") < runner.index("Invoke-BackupCommand 'BACKUP DATABASE") < runner.index("Invoke-BackupCommand 'RESTORE VERIFYONLY") < runner.index("Invoke-SqlFile $migrationPath")
assert "COPY_ONLY, CHECKSUM" in runner
assert "CREATE DATABASE" not in migration.upper()
print("OK: preflight identique, garde de base, verrou de migration et sauvegarde verifiee avant ecriture.")

# Account creation, login, and server permissions all reference the closed catalog.
expected_roles = {"Administrator", "GeneralDirector", "Secretary", "Nurse", "Doctor", "Accountant"}
assert set(all_roles) == expected_roles
assert set(role_values) == expected_roles
assert all(code in dict(poles) for _, code in re.findall(r'new\("([a-z-]+)", "[^"]+", "([a-z]+)", typeof', catalog))
allowed_symbols = expected_roles | {"DoctorRoles", "CareRoles", "ClinicalRoles", "MedicalRecordRoles", "HrRoles", "Doctors", "Care", "All", "StaffRoles", "IsDoctor", "IsCare", "HasSingleRole"}
for parent in ("Controllers", "Data", "Views"):
    for source in (root / parent).rglob("*"):
        if source.suffix in (".cs", ".cshtml"):
            symbols = set(re.findall(r"ClinicRoles\.(\w+)", source.read_text(encoding="utf-8-sig")))
            assert symbols <= allowed_symbols, (source, symbols - allowed_symbols)
assert len(re.findall(r'\("\w+Bootstrap", ClinicRoles\.', read("Data/IdentityInitializer.cs"))) == 6
assert "ClinicPoles.IsValidSelection" in read("Controllers/UsersController.cs")
assert "ClinicRoles.HasSingleRole" in read("Controllers/AccountController.cs")
assert "ClinicRoles.HasSingleRole" in read("Program.cs")
assert "ClinicRoles.MedicalRecordRoles" in read("Controllers/MedicalRecordsController.cs")
assert "ClinicRoles.Accountant" in read("Controllers/PaymentsController.cs")
assert "20261227_SixRoles" in migration and "20261227_SixRoles" in runner
assert "DELETE FROM dbo.AspNetUsers" not in migration
assert "DELETE FROM dbo.StaffProfiles" not in migration
print("OK: six profils uniques, autorisations fermees, migrations et historiques conserves.")
