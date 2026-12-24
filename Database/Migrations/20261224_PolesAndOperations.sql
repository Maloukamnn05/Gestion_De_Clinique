USE [GestionCliniqueDb];
GO
SET XACT_ABORT ON;
GO
BEGIN TRY
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.DatabaseMigrations', N'U') IS NULL
    THROW 50001, 'Initialiser le schema avant cette migration.', 1;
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
        Procedure nvarchar(160) NOT NULL,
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
INSERT dbo.ClinicPoles(Code,Name)
SELECT v.Code,v.Name FROM (VALUES
    (N'administration',N'Pôle administratif'),(N'direction',N'Pôle direction'),
    (N'medecine',N'Pôle médical'),(N'soins',N'Pôle des soins'),
    (N'finances',N'Pôle financier'),(N'technique',N'Pôle médico-technique'),
    (N'patients',N'Espace patients')
) v(Code,Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ClinicPoles p WHERE p.Code = v.Code);
IF OBJECT_ID(N'dbo.ClinicPoleRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClinicPoleRoles (
        RoleName nvarchar(256) NOT NULL PRIMARY KEY,
        PoleCode nvarchar(30) NOT NULL REFERENCES dbo.ClinicPoles(Code)
    );
END;
INSERT dbo.ClinicPoleRoles(PoleCode, RoleName)
SELECT v.PoleCode,v.RoleName FROM (VALUES
    (N'administration',N'Administrateur'),
    (N'administration',N'Directeur administratif'),
    (N'administration',N'Responsable RH'),
    (N'administration',N'Secrétaire'),
    (N'direction',N'Directeur général'),
    (N'medecine',N'Directeur médical'),
    (N'medecine',N'Médecin'),
    (N'medecine',N'Médecin généraliste'),
    (N'medecine',N'Médecin spécialiste'),
    (N'medecine',N'Médecin-chef'),
    (N'soins',N'Assistant médical'),
    (N'soins',N'Infirmier'),
    (N'soins',N'Responsable des soins'),
    (N'finances',N'Comptable'),
    (N'finances',N'Directeur financier'),
    (N'finances',N'Responsable facturation'),
    (N'finances',N'Responsable mutuelles'),
    (N'technique',N'Gestionnaire de stock'),
    (N'technique',N'Maintenance et hygiène'),
    (N'technique',N'Pharmacien'),
    (N'technique',N'Responsable des services techniques'),
    (N'technique',N'Responsable informatique'),
    (N'patients',N'Patient')
) v(PoleCode,RoleName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ClinicPoleRoles p WHERE p.RoleName = v.RoleName);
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
    FROM dbo.AspNetUsers;
    INSERT dbo.DatabaseMigrations(Version, Description) VALUES (N'20261224_PolesAndOperations', N'Pôles, modules opérationnels et notifications par utilisateur');
END;
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
