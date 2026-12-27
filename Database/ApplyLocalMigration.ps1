#requires -Version 5.1
<#
.SYNOPSIS
  Controle et applique la migration des poles sur la base locale GestionCliniqueDb.
.DESCRIPTION
  Lecture seule par defaut. -Apply exige une sauvegarde COPY_ONLY avec CHECKSUM
  et RESTORE VERIFYONLY avant toute modification. Ne cree pas de nouvelle base,
  ne lance pas les scripts de demonstration et ne modifie aucun mot de passe.
  A executer depuis le PC Windows qui accede a SQL Server.
#>
[CmdletBinding()]
param(
    [ValidateNotNullOrEmpty()][string]$ServerInstance = 'Malouka',
    [ValidateNotNullOrEmpty()][string]$Database = 'GestionCliniqueDb',
    [string]$BackupDirectory,
    [switch]$Apply
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if ($Database -ne 'GestionCliniqueDb') {
    throw 'Cette migration est reservee a GestionCliniqueDb. Aucune autre base ne sera modifiee.'
}
$preflightPath = Join-Path $PSScriptRoot 'Migrations/20261224_Preflight_Local.sql'
$migrationPath = Join-Path $PSScriptRoot 'Migrations/20261224_PolesAndOperations.sql'
foreach ($file in @($preflightPath, $migrationPath)) {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Script manquant : $file" }
}
# Windows integrated security; no login/password in the repository.
# Use canonical ADO.NET keywords via the indexer: Windows PowerShell adapts
# DbConnectionStringBuilder as a dictionary and rejects CLR names (e.g. DataSource).
Add-Type -AssemblyName System.Data
$builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$builder['Data Source'] = $ServerInstance
$builder['Initial Catalog'] = $Database
$builder['Integrated Security'] = $true
$builder['Encrypt'] = $true
# SQL Server local often uses its self-signed certificate.
$builder['TrustServerCertificate'] = $true
$builder['Connect Timeout'] = 15
$builder['Application Name'] = 'CliniqueEMSI-LocalMigration'
$connection = [System.Data.SqlClient.SqlConnection]::new($builder.ToString())

function Invoke-ReadTable {
    param([string]$Sql)
    $command = $connection.CreateCommand()
    $command.CommandText = $Sql
    $command.CommandTimeout = 120
    try {
        $reader = $command.ExecuteReader()
        try {
            $table = New-Object System.Data.DataTable
            $table.Load($reader)
            return ,$table
        } finally { $reader.Dispose() }
    } finally { $command.Dispose() }
}

function Invoke-BackupCommand {
    param([string]$Sql, [string]$Path)
    $command = $connection.CreateCommand()
    $command.CommandText = $Sql
    $command.CommandTimeout = 0
    [void]$command.Parameters.Add('@BackupPath', [System.Data.SqlDbType]::NVarChar, 4000)
    $command.Parameters['@BackupPath'].Value = $Path
    try { [void]$command.ExecuteNonQuery() } finally { $command.Dispose() }
}

function Invoke-SqlFile {
    param([string]$Path)
    $sql = [System.IO.File]::ReadAllText($Path, [System.Text.Encoding]::UTF8)
    # GO is a client-side batch separator; it is not T-SQL.
    foreach ($batch in [regex]::Split($sql, '(?im)^\s*GO\s*(?:--[^\r\n]*)?$')) {
        if ([string]::IsNullOrWhiteSpace($batch)) { continue }
        $command = $connection.CreateCommand()
        $command.CommandText = $batch
        $command.CommandTimeout = 0
        try { [void]$command.ExecuteNonQuery() } finally { $command.Dispose() }
    }
}

try {
    Write-Host "Connexion a $ServerInstance / $Database (authentification Windows)..."
    $connection.Open()
    $before = Invoke-ReadTable ([System.IO.File]::ReadAllText($preflightPath, [System.Text.Encoding]::UTF8))
    if ($before.Rows.Count -ne 1) { throw 'Le controle du schema n a pas retourne le resultat attendu.' }
    Write-Host 'Schema preexistant compatible :'
    $before | Format-Table -AutoSize | Out-Host
    if (-not $Apply) {
        Write-Host 'Diagnostic uniquement : aucune modification ni sauvegarde realisee.'
        Write-Host 'Relancer avec -Apply apres avoir arrete l application.'
        return
    }

    # Server-side backup directory (SQL Server service account must have write access).
    if ([string]::IsNullOrWhiteSpace($BackupDirectory)) {
        $directoryTable = Invoke-ReadTable "SELECT CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultBackupPath')) AS BackupDir;"
        if ($directoryTable.Rows.Count -ne 1 -or $directoryTable.Rows[0]['BackupDir'] -is [DBNull]) {
            throw 'Chemin de sauvegarde SQL indisponible. Indiquer -BackupDirectory (chemin sur le serveur SQL).'
        }
        $BackupDirectory = [string]$directoryTable.Rows[0]['BackupDir']
    }
    if ([string]::IsNullOrWhiteSpace($BackupDirectory)) { throw 'Le dossier de sauvegarde SQL est vide.' }
    $filename = 'GestionCliniqueDb_avant_poles_{0}_{1}.bak' -f (Get-Date -Format 'yyyyMMdd_HHmmss'), ([Guid]::NewGuid().ToString('N').Substring(0, 8))
    $backup = Join-Path $BackupDirectory $filename
    Write-Host "Sauvegarde locale COPY_ONLY : $backup"
    Invoke-BackupCommand 'BACKUP DATABASE [GestionCliniqueDb] TO DISK=@BackupPath WITH COPY_ONLY, CHECKSUM;' $backup
    Invoke-BackupCommand 'RESTORE VERIFYONLY FROM DISK=@BackupPath WITH CHECKSUM;' $backup
    Write-Host 'Sauvegarde verifiee. Application de la migration transactionnelle...'
    Invoke-SqlFile $migrationPath

    $after = Invoke-ReadTable ([System.IO.File]::ReadAllText($preflightPath, [System.Text.Encoding]::UTF8))
    $marker = Invoke-ReadTable "SELECT COUNT(*) AS Applied FROM dbo.DatabaseMigrations WHERE Version IN (N'20261224_PolesAndOperations', N'20261227_SixRoles');"
    if ($after.Rows.Count -ne 1 -or [int]$after.Rows[0]['TablesExtensionPresentes'] -ne 17 -or [int]$marker.Rows[0]['Applied'] -ne 2) {
        throw 'Verification post-migration incomplete. Conserver la sauvegarde et examiner le schema.'
    }
    Write-Host 'Migration confirmee : 17 tables presentes et catalogue de six roles enregistre.'
    $after | Format-Table -AutoSize | Out-Host
    foreach ($count in @('Comptes','Patients','Medecins','RendezVous','Personnel')) {
        if ($before.Rows[0][$count] -ne $after.Rows[0][$count]) {
            Write-Warning "Le compteur $count a change. Verifier si une autre session utilisait la base."
        }
    }
    Write-Host "Sauvegarde conservee : $backup"
    Write-Host 'Relancer le projet avec les six profils. Les anciens comptes sans role valide restent archives.'
} catch {
    throw ("Migration interrompue : " + $_.Exception.Message)
} finally {
    if ($connection.State -ne [System.Data.ConnectionState]::Closed) { $connection.Close() }
    $connection.Dispose()
}
