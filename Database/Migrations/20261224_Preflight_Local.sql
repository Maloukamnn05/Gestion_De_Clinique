-- Read-only preflight. Run with GestionCliniqueDb selected.
SET NOCOUNT ON;
IF DB_NAME() <> N'GestionCliniqueDb'
    THROW 50001, 'Selectionner explicitement GestionCliniqueDb.', 1;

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

SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')) AS Instance,
       DB_NAME() AS Base,
       (SELECT COUNT(*) FROM dbo.AspNetUsers) AS Comptes,
       (SELECT COUNT(*) FROM dbo.Patients) AS Patients,
       (SELECT COUNT(*) FROM dbo.Doctors) AS Medecins,
       (SELECT COUNT(*) FROM dbo.Appointments) AS RendezVous,
       (SELECT COUNT(*) FROM dbo.StaffProfiles) AS Personnel,
       (SELECT COUNT(DISTINCT TableName) FROM @ExpectedColumns
        WHERE TableName NOT IN (N'AspNetUsers',N'Patients',N'Doctors',N'StaffProfiles',N'DatabaseMigrations')
        AND OBJECT_ID(N'dbo.' + QUOTENAME(TableName), N'U') IS NOT NULL) AS TablesExtensionPresentes,
       17 AS TablesExtensionAttendues;
