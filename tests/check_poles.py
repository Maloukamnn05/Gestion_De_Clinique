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
assert len(poles) == 7
all_roles = []
for code, members in poles:
    for role in re.findall(r'ClinicRoles\.(\w+)', members):
        all_roles.append(role)
        assert f"(N'{code}',N'{role_values[role]}')" in migration
assert len(all_roles) == len(set(all_roles)) == 23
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
assert "ClinicPoles.All.Any" in read("Controllers/AccountController.cs")
print("OK: 7 pôles, 23 fonctions, 13 modules typés, 17 tables supplémentaires, navigation et contrôles structuraux.")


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
