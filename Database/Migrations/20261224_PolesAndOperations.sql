SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
IF DB_NAME() <> N'GestionCliniqueDb'
    THROW 50001, 'Selectionner explicitement GestionCliniqueDb avant la migration.', 1;
BEGIN TRANSACTION;
DECLARE @LockResult int;
EXEC @LockResult = sys.sp_getapplock @Resource=N'CliniqueEMSI.PolesMigration',
    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=15000;
IF @LockResult < 0 THROW 50005, 'Une autre migration est en cours.', 1;

-- BEGIN LOCAL SCHEMA CONTRACT (identical in preflight and migration)
DECLARE @RequiredLegacy TABLE (TableName sysname PRIMARY KEY);
INSERT @RequiredLegacy VALUES
    (N'AspNetUsers'),(N'AspNetRoles'),(N'AspNetUserRoles'),(N'Patients'),
    (N'Doctors'),(N'Appointments'),(N'Consultations'),(N'StaffProfiles'),(N'AttendanceRecords');

DECLARE @ExpectedColumns TABLE (
    TableName sysname, ColumnName sysname, TypeName sysname,
    MaxLength smallint NULL, PrecisionValue tinyint NULL, ScaleValue tinyint NULL,
    IsNullable bit, IsIdentity bit NULL,
    PRIMARY KEY(TableName, ColumnName)
);
INSERT @ExpectedColumns VALUES
    (N'AspNetUsers', N'Id', N'nvarchar', 900, NULL, NULL, 0, NULL),
    (N'Patients', N'Id', N'int', NULL, NULL, NULL, 0, NULL),
    (N'Doctors', N'Id', N'int', NULL, NULL, NULL, 0, NULL),
    (N'StaffProfiles', N'Id', N'int', NULL, NULL, NULL, 0, NULL),
    (N'DatabaseMigrations', N'Version', N'nvarchar', 160, NULL, NULL, 0, NULL),
    (N'DatabaseMigrations', N'Description', N'nvarchar', 500, NULL, NULL, 0, NULL),
    (N'DatabaseMigrations', N'AppliedAtUtc', N'datetime2', NULL, NULL, 7, 0, NULL),
    (N'PoleBeds', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleBeds', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleBeds', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleBeds', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleBeds', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleBeds', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleBeds', N'BedType', N'nvarchar', 30, NULL, NULL, 0, 0),
    (N'PoleBeds', N'Ward', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleBeds', N'BedNumber', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleBeds', N'RoomNumber', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PolePrescriptions', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PolePrescriptions', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PolePrescriptions', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'IssuedOn', N'date', NULL, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'Directions', N'nvarchar', 3000, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'Medication', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'DoctorId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PolePrescriptions', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleHospitalizations', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleHospitalizations', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleHospitalizations', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleHospitalizations', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleHospitalizations', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleHospitalizations', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleHospitalizations', N'Reason', N'nvarchar', 1000, NULL, NULL, 1, 0),
    (N'PoleHospitalizations', N'DischargedAt', N'datetime2', NULL, NULL, 7, 1, 0),
    (N'PoleHospitalizations', N'AdmittedAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleHospitalizations', N'BedId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleHospitalizations', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleEmergencys', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleEmergencys', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleEmergencys', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'Orientation', N'nvarchar', 320, NULL, NULL, 1, 0),
    (N'PoleEmergencys', N'Reason', N'nvarchar', 1000, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'Priority', N'nvarchar', 22, NULL, NULL, 0, 0),
    (N'PoleEmergencys', N'ArrivedAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleEmergencys', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleLabExams', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleLabExams', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleLabExams', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleLabExams', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleLabExams', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleLabExams', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleLabExams', N'Result', N'nvarchar', 3000, NULL, NULL, 1, 0),
    (N'PoleLabExams', N'SampleReference', N'nvarchar', 200, NULL, NULL, 1, 0),
    (N'PoleLabExams', N'RequestedAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleLabExams', N'ExamName', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleLabExams', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleImagings', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleImagings', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleImagings', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleImagings', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleImagings', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleImagings', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleImagings', N'Report', N'nvarchar', 3000, NULL, NULL, 1, 0),
    (N'PoleImagings', N'ScheduledAt', N'datetime2', NULL, NULL, 7, 1, 0),
    (N'PoleImagings', N'ExamName', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleImagings', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleDrugStocks', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleDrugStocks', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleDrugStocks', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'ExpiryDate', N'date', NULL, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'AlertThreshold', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'Quantity', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'Batch', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleDrugStocks', N'Medication', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleSurgerys', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSurgerys', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSurgerys', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'EndsAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSurgerys', N'StartsAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSurgerys', N'OperatingRoom', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'Procedure', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'DoctorId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleSurgerys', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleEquipments', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleEquipments', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleEquipments', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'NextMaintenance', N'date', NULL, NULL, NULL, 1, 0),
    (N'PoleEquipments', N'LastMaintenance', N'date', NULL, NULL, NULL, 1, 0),
    (N'PoleEquipments', N'Location', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'Name', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleEquipments', N'AssetCode', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleSupplierOrders', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSupplierOrders', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleSupplierOrders', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'Contact', N'nvarchar', 400, NULL, NULL, 1, 0),
    (N'PoleSupplierOrders', N'OrderedOn', N'date', NULL, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'TotalAmount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PoleSupplierOrders', N'Quantity', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'Item', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'OrderNumber', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleSupplierOrders', N'SupplierName', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleInvoices', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleInvoices', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleInvoices', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'IssuedOn', N'date', NULL, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'PaidAmount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PoleInvoices', N'TotalAmount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PoleInvoices', N'Description', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'InvoiceNumber', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleInvoices', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleInsuranceClaims', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleInsuranceClaims', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleInsuranceClaims', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'SubmittedOn', N'date', NULL, NULL, NULL, 1, 0),
    (N'PoleInsuranceClaims', N'ReimbursedAmount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PoleInsuranceClaims', N'RequestedAmount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PoleInsuranceClaims', N'ClaimReference', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'Insurer', N'nvarchar', 320, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'InvoiceId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleInsuranceClaims', N'PatientId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PoleShifts', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PoleShifts', N'Status', N'nvarchar', 80, NULL, NULL, 0, 0),
    (N'PoleShifts', N'CreatedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PoleShifts', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleShifts', N'UpdatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleShifts', N'RowVersion', N'timestamp', NULL, NULL, NULL, 0, 0),
    (N'PoleShifts', N'Location', N'nvarchar', 320, NULL, NULL, 1, 0),
    (N'PoleShifts', N'EndsAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleShifts', N'StartsAt', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'PoleShifts', N'ShiftType', N'nvarchar', 20, NULL, NULL, 0, 0),
    (N'PoleShifts', N'StaffProfileId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PolePayments', N'Id', N'int', NULL, NULL, NULL, 0, 1),
    (N'PolePayments', N'InvoiceId', N'int', NULL, NULL, NULL, 0, 0),
    (N'PolePayments', N'Amount', N'decimal', NULL, 18, 2, 0, 0),
    (N'PolePayments', N'Reference', N'nvarchar', 160, NULL, NULL, 0, 0),
    (N'PolePayments', N'Method', N'nvarchar', 60, NULL, NULL, 0, 0),
    (N'PolePayments', N'RecordedByUserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'PolePayments', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'ClinicPoles', N'Code', N'nvarchar', 60, NULL, NULL, 0, 0),
    (N'ClinicPoles', N'Name', N'nvarchar', 200, NULL, NULL, 0, 0),
    (N'ClinicPoles', N'Description', N'nvarchar', 1000, NULL, NULL, 1, 0),
    (N'ClinicPoleRoles', N'RoleName', N'nvarchar', 512, NULL, NULL, 0, 0),
    (N'ClinicPoleRoles', N'PoleCode', N'nvarchar', 60, NULL, NULL, 0, 0),
    (N'ClinicNotifications', N'Id', N'bigint', NULL, NULL, NULL, 0, 1),
    (N'ClinicNotifications', N'UserId', N'nvarchar', 900, NULL, NULL, 0, 0),
    (N'ClinicNotifications', N'Title', N'nvarchar', 240, NULL, NULL, 0, 0),
    (N'ClinicNotifications', N'Message', N'nvarchar', 1000, NULL, NULL, 0, 0),
    (N'ClinicNotifications', N'ModuleKey', N'nvarchar', 100, NULL, NULL, 1, 0),
    (N'ClinicNotifications', N'CreatedAtUtc', N'datetime2', NULL, NULL, 7, 0, 0),
    (N'ClinicNotifications', N'ReadAtUtc', N'datetime2', NULL, NULL, 7, 1, 0);

DECLARE @Problem nvarchar(2048);
SELECT TOP (1) @Problem = N'Table historique absente : dbo.' + l.TableName
FROM @RequiredLegacy l
WHERE OBJECT_ID(N'dbo.' + QUOTENAME(l.TableName), N'U') IS NULL
ORDER BY l.TableName;
IF @Problem IS NOT NULL THROW 50002, @Problem, 1;

-- An existing table is never silently reused if its required columns differ.
SELECT TOP (1) @Problem = N'Schema incompatible : dbo.' + e.TableName + N'.' + e.ColumnName
FROM @ExpectedColumns e
JOIN sys.tables t ON t.object_id = OBJECT_ID(N'dbo.' + QUOTENAME(e.TableName), N'U')
LEFT JOIN sys.columns c ON c.object_id = t.object_id AND c.name = e.ColumnName
WHERE c.column_id IS NULL OR TYPE_NAME(c.system_type_id) <> e.TypeName
   OR (e.MaxLength IS NOT NULL AND c.max_length <> e.MaxLength)
   OR (e.PrecisionValue IS NOT NULL AND c.precision <> e.PrecisionValue)
   OR (e.ScaleValue IS NOT NULL AND c.scale <> e.ScaleValue)
   OR c.is_nullable <> e.IsNullable
   OR (e.IsIdentity IS NOT NULL AND c.is_identity <> e.IsIdentity)
ORDER BY e.TableName, e.ColumnName;
IF @Problem IS NOT NULL THROW 50003, @Problem, 1;

-- Foreign keys in the migration need an actual single-column unique key.
SELECT TOP (1) @Problem = N'Cle unique Id absente : dbo.' + r.TableName
FROM (VALUES (N'AspNetUsers'),(N'Patients'),(N'Doctors'),(N'StaffProfiles')) r(TableName)
WHERE NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
    JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
    WHERE i.object_id=OBJECT_ID(N'dbo.' + QUOTENAME(r.TableName))
      AND i.is_unique=1 AND i.has_filter=0 AND i.is_disabled=0 AND i.is_hypothetical=0
      AND ic.key_ordinal=1 AND c.name=N'Id'
      AND NOT EXISTS (SELECT 1 FROM sys.index_columns ic2
          WHERE ic2.object_id=i.object_id AND ic2.index_id=i.index_id AND ic2.key_ordinal>1)
);
IF @Problem IS NOT NULL THROW 50004, @Problem, 1;
-- END LOCAL SCHEMA CONTRACT

IF OBJECT_ID(N'dbo.DatabaseMigrations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DatabaseMigrations (
        Version nvarchar(80) NOT NULL PRIMARY KEY,
        Description nvarchar(250) NOT NULL,
        AppliedAtUtc datetime2(7) NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;
IF OBJECT_ID(N'dbo.PoleBeds', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleBeds
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        BedType nvarchar(15) NOT NULL,
        Ward nvarchar(160) NOT NULL,
        BedNumber nvarchar(160) NOT NULL,
        RoomNumber nvarchar(160) NOT NULL,
        CONSTRAINT FK_PoleBeds_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleBeds_Status CHECK (Status IN (N'Disponible', N'Indisponible', N'Maintenance')),
        CONSTRAINT UQ_PoleBeds_Reference UNIQUE (RoomNumber, BedNumber)
    );
    CREATE INDEX IX_PoleBeds_Status ON dbo.PoleBeds(Status);
END;
IF OBJECT_ID(N'dbo.PolePrescriptions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PolePrescriptions
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        IssuedOn date NOT NULL,
        Directions nvarchar(1500) NOT NULL,
        Medication nvarchar(160) NOT NULL,
        DoctorId int NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PolePrescriptions_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PolePrescriptions_Status CHECK (Status IN (N'Brouillon', N'Validée', N'Délivrée', N'Annulée')),
        CONSTRAINT FK_PolePrescriptions_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT FK_PolePrescriptions_DoctorId FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id)
    );
    CREATE INDEX IX_PolePrescriptions_Status ON dbo.PolePrescriptions(Status);
END;
IF OBJECT_ID(N'dbo.PoleHospitalizations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleHospitalizations
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Reason nvarchar(500) NULL,
        DischargedAt datetime2(7) NULL,
        AdmittedAt datetime2(7) NOT NULL,
        BedId int NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleHospitalizations_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleHospitalizations_Status CHECK (Status IN (N'Admission prévue', N'Hospitalisé', N'Sorti', N'Annulé')),
        CONSTRAINT FK_PoleHospitalizations_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT FK_PoleHospitalizations_BedId FOREIGN KEY (BedId) REFERENCES dbo.PoleBeds(Id),
        CONSTRAINT CK_PoleHospitalizations_Coherence CHECK (DischargedAt IS NULL OR DischargedAt >= AdmittedAt)
    );
    CREATE INDEX IX_PoleHospitalizations_Status ON dbo.PoleHospitalizations(Status);
    CREATE UNIQUE INDEX UX_PoleHospitalizations_OccupiedBed ON dbo.PoleHospitalizations(BedId) WHERE Status = N'Hospitalisé';
END;
IF OBJECT_ID(N'dbo.PoleEmergencys', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleEmergencys
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Orientation nvarchar(160) NULL,
        Reason nvarchar(500) NOT NULL,
        Priority nvarchar(11) NOT NULL,
        ArrivedAt datetime2(7) NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleEmergencys_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleEmergencys_Status CHECK (Status IN (N'En attente', N'En prise en charge', N'Orienté', N'Clôturé')),
        CONSTRAINT FK_PoleEmergencys_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id)
    );
    CREATE INDEX IX_PoleEmergencys_Status ON dbo.PoleEmergencys(Status);
END;
IF OBJECT_ID(N'dbo.PoleLabExams', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleLabExams
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Result nvarchar(1500) NULL,
        SampleReference nvarchar(100) NULL,
        RequestedAt datetime2(7) NOT NULL,
        ExamName nvarchar(160) NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleLabExams_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleLabExams_Status CHECK (Status IN (N'Demandé', N'Prélèvement effectué', N'Résultat saisi', N'Annulé')),
        CONSTRAINT FK_PoleLabExams_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id)
    );
    CREATE INDEX IX_PoleLabExams_Status ON dbo.PoleLabExams(Status);
END;
IF OBJECT_ID(N'dbo.PoleImagings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleImagings
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Report nvarchar(1500) NULL,
        ScheduledAt datetime2(7) NULL,
        ExamName nvarchar(160) NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleImagings_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleImagings_Status CHECK (Status IN (N'Demandé', N'Planifié', N'Compte rendu saisi', N'Annulé')),
        CONSTRAINT FK_PoleImagings_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id)
    );
    CREATE INDEX IX_PoleImagings_Status ON dbo.PoleImagings(Status);
END;
IF OBJECT_ID(N'dbo.PoleDrugStocks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleDrugStocks
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        ExpiryDate date NOT NULL,
        AlertThreshold int NOT NULL,
        Quantity int NOT NULL,
        Batch nvarchar(160) NOT NULL,
        Medication nvarchar(160) NOT NULL,
        CONSTRAINT FK_PoleDrugStocks_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleDrugStocks_Status CHECK (Status IN (N'En stock', N'En rupture', N'Retiré')),
        CONSTRAINT CK_PoleDrugStocks_Quantity CHECK (Quantity >= 0),
        CONSTRAINT CK_PoleDrugStocks_AlertThreshold CHECK (AlertThreshold >= 0),
        CONSTRAINT UQ_PoleDrugStocks_Reference UNIQUE (Medication, Batch)
    );
    CREATE INDEX IX_PoleDrugStocks_Status ON dbo.PoleDrugStocks(Status);
END;
IF OBJECT_ID(N'dbo.PoleSurgerys', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleSurgerys
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        EndsAt datetime2(7) NOT NULL,
        StartsAt datetime2(7) NOT NULL,
        OperatingRoom nvarchar(160) NOT NULL,
        [Procedure] nvarchar(160) NOT NULL,
        DoctorId int NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleSurgerys_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleSurgerys_Status CHECK (Status IN (N'Planifiée', N'En cours', N'Terminée', N'Annulée')),
        CONSTRAINT FK_PoleSurgerys_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT FK_PoleSurgerys_DoctorId FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id),
        CONSTRAINT CK_PoleSurgerys_Coherence CHECK (EndsAt > StartsAt)
    );
    CREATE INDEX IX_PoleSurgerys_Status ON dbo.PoleSurgerys(Status);
END;
IF OBJECT_ID(N'dbo.PoleEquipments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleEquipments
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        NextMaintenance date NULL,
        LastMaintenance date NULL,
        Location nvarchar(160) NOT NULL,
        Name nvarchar(160) NOT NULL,
        AssetCode nvarchar(160) NOT NULL,
        CONSTRAINT FK_PoleEquipments_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleEquipments_Status CHECK (Status IN (N'Opérationnel', N'Maintenance', N'Hors service', N'Retiré')),
        CONSTRAINT UQ_PoleEquipments_Reference UNIQUE (AssetCode)
    );
    CREATE INDEX IX_PoleEquipments_Status ON dbo.PoleEquipments(Status);
END;
IF OBJECT_ID(N'dbo.PoleSupplierOrders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleSupplierOrders
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Contact nvarchar(200) NULL,
        OrderedOn date NOT NULL,
        TotalAmount decimal(18,2) NOT NULL,
        Quantity int NOT NULL,
        Item nvarchar(160) NOT NULL,
        OrderNumber nvarchar(160) NOT NULL,
        SupplierName nvarchar(160) NOT NULL,
        CONSTRAINT FK_PoleSupplierOrders_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleSupplierOrders_Status CHECK (Status IN (N'À commander', N'Commandée', N'Livrée', N'Annulée')),
        CONSTRAINT CK_PoleSupplierOrders_Quantity CHECK (Quantity >= 1),
        CONSTRAINT CK_PoleSupplierOrders_TotalAmount CHECK (TotalAmount >= 0),
        CONSTRAINT UQ_PoleSupplierOrders_Reference UNIQUE (OrderNumber)
    );
    CREATE INDEX IX_PoleSupplierOrders_Status ON dbo.PoleSupplierOrders(Status);
END;
IF OBJECT_ID(N'dbo.PoleInvoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleInvoices
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        IssuedOn date NOT NULL,
        PaidAmount decimal(18,2) NOT NULL,
        TotalAmount decimal(18,2) NOT NULL,
        Description nvarchar(160) NOT NULL,
        InvoiceNumber nvarchar(160) NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleInvoices_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleInvoices_Status CHECK (Status IN (N'Émise', N'Partiellement réglée', N'Réglée', N'Annulée')),
        CONSTRAINT FK_PoleInvoices_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT CK_PoleInvoices_TotalAmount CHECK (TotalAmount >= 0),
        CONSTRAINT CK_PoleInvoices_PaidAmount CHECK (PaidAmount >= 0),
        CONSTRAINT UQ_PoleInvoices_Reference UNIQUE (InvoiceNumber),
        CONSTRAINT CK_PoleInvoices_Coherence CHECK (PaidAmount <= TotalAmount)
    );
    CREATE INDEX IX_PoleInvoices_Status ON dbo.PoleInvoices(Status);
END;
IF OBJECT_ID(N'dbo.PoleInsuranceClaims', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleInsuranceClaims
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        SubmittedOn date NULL,
        ReimbursedAmount decimal(18,2) NOT NULL,
        RequestedAmount decimal(18,2) NOT NULL,
        ClaimReference nvarchar(160) NOT NULL,
        Insurer nvarchar(160) NOT NULL,
        InvoiceId int NOT NULL,
        PatientId int NOT NULL,
        CONSTRAINT FK_PoleInsuranceClaims_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleInsuranceClaims_Status CHECK (Status IN (N'À constituer', N'Transmise', N'Acceptée', N'Refusée', N'Remboursée')),
        CONSTRAINT FK_PoleInsuranceClaims_PatientId FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT FK_PoleInsuranceClaims_InvoiceId FOREIGN KEY (InvoiceId) REFERENCES dbo.PoleInvoices(Id),
        CONSTRAINT CK_PoleInsuranceClaims_RequestedAmount CHECK (RequestedAmount >= 0),
        CONSTRAINT CK_PoleInsuranceClaims_ReimbursedAmount CHECK (ReimbursedAmount >= 0),
        CONSTRAINT UQ_PoleInsuranceClaims_Reference UNIQUE (ClaimReference),
        CONSTRAINT CK_PoleInsuranceClaims_Coherence CHECK (ReimbursedAmount <= RequestedAmount)
    );
    CREATE INDEX IX_PoleInsuranceClaims_Status ON dbo.PoleInsuranceClaims(Status);
END;
IF OBJECT_ID(N'dbo.PoleShifts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PoleShifts
    (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status nvarchar(40) NOT NULL,
        CreatedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL,
        RowVersion rowversion NOT NULL,
        Location nvarchar(160) NULL,
        EndsAt datetime2(7) NOT NULL,
        StartsAt datetime2(7) NOT NULL,
        ShiftType nvarchar(10) NOT NULL,
        StaffProfileId int NOT NULL,
        CONSTRAINT FK_PoleShifts_Owner FOREIGN KEY (CreatedByUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT CK_PoleShifts_Status CHECK (Status IN (N'Prévu', N'Confirmé', N'Effectué', N'Annulé')),
        CONSTRAINT FK_PoleShifts_StaffProfileId FOREIGN KEY (StaffProfileId) REFERENCES dbo.StaffProfiles(Id),
        CONSTRAINT CK_PoleShifts_Coherence CHECK (EndsAt > StartsAt)
    );
    CREATE INDEX IX_PoleShifts_Status ON dbo.PoleShifts(Status);
END;
IF OBJECT_ID(N'dbo.PolePayments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PolePayments (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        InvoiceId int NOT NULL,
        Amount decimal(18,2) NOT NULL CHECK (Amount > 0),
        Reference nvarchar(80) NOT NULL UNIQUE,
        Method nvarchar(30) NOT NULL,
        RecordedByUserId nvarchar(450) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        CONSTRAINT FK_PolePayments_Invoice FOREIGN KEY (InvoiceId) REFERENCES dbo.PoleInvoices(Id),
        CONSTRAINT FK_PolePayments_User FOREIGN KEY (RecordedByUserId) REFERENCES dbo.AspNetUsers(Id)
    );
END;
IF OBJECT_ID(N'dbo.ClinicPoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClinicPoles (
        Code nvarchar(30) NOT NULL PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        Description nvarchar(500) NULL
    );
END;
-- Catalogue unique : cinq services, six profils. Les tables métier restent intactes.
DECLARE @ExpectedPoles TABLE (Code nvarchar(30) PRIMARY KEY, Name nvarchar(100));
INSERT @ExpectedPoles VALUES
    (N'administration',N'Administration et accueil'),(N'direction',N'Direction'),
    (N'medecine',N'Médecine'),(N'soins',N'Soins'),(N'finances',N'Finances');
UPDATE p SET Name=e.Name FROM dbo.ClinicPoles p JOIN @ExpectedPoles e ON e.Code=p.Code;
INSERT dbo.ClinicPoles(Code,Name)
SELECT e.Code,e.Name FROM @ExpectedPoles e WHERE NOT EXISTS (SELECT 1 FROM dbo.ClinicPoles p WHERE p.Code=e.Code);
IF OBJECT_ID(N'dbo.ClinicPoleRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClinicPoleRoles (
        RoleName nvarchar(256) NOT NULL PRIMARY KEY,
        PoleCode nvarchar(30) NOT NULL REFERENCES dbo.ClinicPoles(Code)
    );
END;
DECLARE @ExpectedPoleRoles TABLE (PoleCode nvarchar(30), RoleName nvarchar(256) PRIMARY KEY);
INSERT @ExpectedPoleRoles(PoleCode, RoleName) VALUES
    (N'administration',N'Administrateur'),
    (N'administration',N'Secrétaire d''accueil'),
    (N'direction',N'Directeur général'),
    (N'medecine',N'Médecin'),
    (N'soins',N'Infirmière'),
    (N'finances',N'Comptable');
-- Repair the catalog and remove obsolete service/role metadata, never patient/business rows.
DELETE p FROM dbo.ClinicPoleRoles p WHERE NOT EXISTS (SELECT 1 FROM @ExpectedPoleRoles e WHERE e.RoleName=p.RoleName COLLATE Latin1_General_100_BIN2);
UPDATE p SET PoleCode=e.PoleCode FROM dbo.ClinicPoleRoles p JOIN @ExpectedPoleRoles e ON e.RoleName=p.RoleName;
INSERT dbo.ClinicPoleRoles(PoleCode,RoleName)
SELECT e.PoleCode,e.RoleName FROM @ExpectedPoleRoles e
WHERE NOT EXISTS (SELECT 1 FROM dbo.ClinicPoleRoles p WHERE p.RoleName=e.RoleName);
DELETE p FROM dbo.ClinicPoles p WHERE NOT EXISTS (SELECT 1 FROM @ExpectedPoles e WHERE e.Code=p.Code);

-- Ensure canonical Identity roles. Preserve existing canonical role IDs.
INSERT dbo.AspNetRoles(Id,Name,NormalizedName,ConcurrencyStamp)
SELECT CONVERT(nvarchar(36),NEWID()), e.RoleName, UPPER(e.RoleName), CONVERT(nvarchar(36),NEWID())
FROM @ExpectedPoleRoles e
WHERE NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles r WHERE r.NormalizedName=UPPER(e.RoleName));
-- Only equivalent titles are migrated automatically. Distinct job functions are not promoted.
DECLARE @Aliases TABLE (OldName nvarchar(256) PRIMARY KEY, NewName nvarchar(256));
INSERT @Aliases VALUES
    (N'Secrétaire',N'Secrétaire d''accueil'),
    (N'Infirmier',N'Infirmière');
DECLARE @Targets TABLE (UserId nvarchar(450), RoleName nvarchar(256), PRIMARY KEY NONCLUSTERED(UserId,RoleName));
INSERT @Targets
SELECT DISTINCT ur.UserId, COALESCE(a.NewName,e.RoleName)
FROM dbo.AspNetUserRoles ur
JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId
LEFT JOIN @Aliases a ON a.OldName=r.Name COLLATE Latin1_General_100_BIN2
LEFT JOIN @ExpectedPoleRoles e ON e.RoleName=r.Name COLLATE Latin1_General_100_BIN2
WHERE COALESCE(a.NewName,e.RoleName) IS NOT NULL;
DECLARE @Single TABLE (UserId nvarchar(450) PRIMARY KEY, RoleName nvarchar(256));
INSERT @Single SELECT UserId,MIN(RoleName) FROM @Targets GROUP BY UserId HAVING COUNT(*)=1;

-- If an active admin existed, never silently leave the clinic without one.
IF EXISTS (SELECT 1 FROM dbo.AspNetUsers u JOIN dbo.AspNetUserRoles ur ON ur.UserId=u.Id
    JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name=N'Administrateur' AND (u.LockoutEnd IS NULL OR u.LockoutEnd<=SYSUTCDATETIME()))
AND NOT EXISTS (SELECT 1 FROM @Single s JOIN dbo.AspNetUsers u ON u.Id=s.UserId
    WHERE s.RoleName=N'Administrateur' AND (u.LockoutEnd IS NULL OR u.LockoutEnd<=SYSUTCDATETIME()))
    THROW 50009, 'Migration refusee : aucun administrateur actif avec un role unique ne resterait.', 1;

-- Invalidate changed sessions. Accounts with no unambiguous supported role become
-- historical archives; their IDs, passwords, staff, appointments and records are retained.
DECLARE @Affected TABLE (UserId nvarchar(450) PRIMARY KEY);
INSERT @Affected
SELECT u.Id FROM dbo.AspNetUsers u
LEFT JOIN @Single s ON s.UserId=u.Id
WHERE (s.UserId IS NULL AND (u.LockoutEnd IS NULL OR u.LockoutEnd < CONVERT(datetimeoffset(7),'9999-12-31T23:59:59.9999999+00:00') OR u.LockoutEnabled=0))
   OR EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId
              WHERE ur.UserId=u.Id AND (s.UserId IS NULL OR r.Name IS NULL OR r.Name COLLATE Latin1_General_100_BIN2<>s.RoleName));
UPDATE u SET SecurityStamp=CONVERT(nvarchar(36),NEWID()), ConcurrencyStamp=CONVERT(nvarchar(36),NEWID())
FROM dbo.AspNetUsers u JOIN @Affected a ON a.UserId=u.Id;
UPDATE u SET LockoutEnabled=1, LockoutEnd=CONVERT(datetimeoffset(7),'9999-12-31T23:59:59.9999999+00:00')
FROM dbo.AspNetUsers u WHERE NOT EXISTS (SELECT 1 FROM @Single s WHERE s.UserId=u.Id);
UPDATE d SET IsActive=0 FROM dbo.Doctors d JOIN dbo.StaffProfiles p ON p.DoctorId=d.Id
WHERE NOT EXISTS (SELECT 1 FROM @Single s WHERE s.UserId=p.UserId);
UPDATE p SET IsActive=0 FROM dbo.StaffProfiles p
WHERE NOT EXISTS (SELECT 1 FROM @Single s WHERE s.UserId=p.UserId);
DELETE ur FROM dbo.AspNetUserRoles ur JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId
WHERE NOT EXISTS (SELECT 1 FROM @Single s WHERE s.UserId=ur.UserId AND s.RoleName=r.Name COLLATE Latin1_General_100_BIN2);
INSERT dbo.AspNetUserRoles(UserId,RoleId)
SELECT s.UserId,r.Id FROM @Single s JOIN dbo.AspNetRoles r ON r.Name COLLATE Latin1_General_100_BIN2=s.RoleName
WHERE NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur WHERE ur.UserId=s.UserId AND ur.RoleId=r.Id);
DELETE r FROM dbo.AspNetRoles r WHERE NOT EXISTS (SELECT 1 FROM @ExpectedPoleRoles e WHERE e.RoleName=r.Name COLLATE Latin1_General_100_BIN2);
IF (SELECT COUNT(*) FROM dbo.AspNetRoles)<>6 OR (SELECT COUNT(*) FROM dbo.ClinicPoles)<>5 OR (SELECT COUNT(*) FROM dbo.ClinicPoleRoles)<>6
    THROW 50008, 'Catalogue des six roles incomplet.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version=N'20261227_SixRoles')
    INSERT dbo.DatabaseMigrations(Version,Description,AppliedAtUtc)
    VALUES (N'20261227_SixRoles',N'Six profils internes, retrait des anciens acces sans suppression des historiques',SYSUTCDATETIME());
IF OBJECT_ID(N'dbo.ClinicNotifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClinicNotifications (
        Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId nvarchar(450) NOT NULL,
        Title nvarchar(120) NOT NULL,
        Message nvarchar(500) NOT NULL,
        ModuleKey nvarchar(50) NULL,
        CreatedAtUtc datetime2(7) NOT NULL,
        ReadAtUtc datetime2(7) NULL,
        CONSTRAINT FK_ClinicNotifications_User FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_ClinicNotifications_User_Read_Created ON dbo.ClinicNotifications(UserId,ReadAtUtc,CreatedAtUtc);
END;
IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseMigrations WHERE Version = N'20261224_PolesAndOperations')
BEGIN
    INSERT dbo.ClinicNotifications(UserId,Title,Message,CreatedAtUtc)
    SELECT Id,N'Bienvenue dans votre espace',N'Votre profil et votre centre de notifications sont disponibles.',SYSUTCDATETIME()
    FROM dbo.AspNetUsers u
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ClinicNotifications n WHERE n.UserId=u.Id AND n.Title=N'Bienvenue dans votre espace');
    INSERT dbo.DatabaseMigrations(Version, Description, AppliedAtUtc)
    VALUES (N'20261224_PolesAndOperations', N'Pôles, modules opérationnels et notifications par utilisateur', SYSUTCDATETIME());
END;
IF EXISTS (SELECT 1 FROM @ExpectedColumns e
    WHERE NOT EXISTS (SELECT 1 FROM sys.columns c WHERE c.object_id=OBJECT_ID(N'dbo.' + QUOTENAME(e.TableName)) AND c.name=e.ColumnName))
    THROW 50007, 'Verification du schema apres creation : objet manquant.', 1;
IF (SELECT COUNT(*) FROM dbo.ClinicPoleRoles p JOIN @ExpectedPoleRoles e ON e.RoleName=p.RoleName AND e.PoleCode=p.PoleCode) <> 6
    THROW 50008, 'Catalogue des six roles incomplet.', 1;
COMMIT TRANSACTION;
PRINT N'Migration des pôles terminée. Les données historiques sont conservées.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
