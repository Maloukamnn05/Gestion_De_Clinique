using Gestion_De_Clinique.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Data;

internal static class OperationsMapping
{
    internal static void Configure(ModelBuilder builder)
    {
        builder.Entity<ClinicPayment>(entity =>
        {
            entity.ToTable("PolePayments");
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.HasIndex(x => x.Reference).IsUnique();
            entity.HasOne<InvoiceRecord>().WithMany().HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.RecordedByUserId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PrescriptionRecord>(entity =>
        {
            entity.ToTable("PolePrescriptions");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Doctor>().WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.IssuedOn).HasColumnType("date");
        });
        builder.Entity<HospitalizationRecord>(entity =>
        {
            entity.ToTable("PoleHospitalizations");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<BedRecord>().WithMany().HasForeignKey(x => x.BedId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.BedId).IsUnique().HasFilter("[Status] = N'Hospitalisé'");
        });
        builder.Entity<BedRecord>(entity =>
        {
            entity.ToTable("PoleBeds");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.RoomNumber, x.BedNumber }).IsUnique();
        });
        builder.Entity<EmergencyRecord>(entity =>
        {
            entity.ToTable("PoleEmergencys");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<LabExamRecord>(entity =>
        {
            entity.ToTable("PoleLabExams");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ImagingRecord>(entity =>
        {
            entity.ToTable("PoleImagings");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<DrugStockRecord>(entity =>
        {
            entity.ToTable("PoleDrugStocks");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.ExpiryDate).HasColumnType("date");
            entity.HasIndex(x => new { x.Medication, x.Batch }).IsUnique();
        });
        builder.Entity<SurgeryRecord>(entity =>
        {
            entity.ToTable("PoleSurgerys");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Doctor>().WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<EquipmentRecord>(entity =>
        {
            entity.ToTable("PoleEquipments");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.LastMaintenance).HasColumnType("date");
            entity.Property(x => x.NextMaintenance).HasColumnType("date");
            entity.HasIndex(x => x.AssetCode).IsUnique();
        });
        builder.Entity<SupplierOrderRecord>(entity =>
        {
            entity.ToTable("PoleSupplierOrders");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.OrderedOn).HasColumnType("date");
            entity.HasIndex(x => x.OrderNumber).IsUnique();
        });
        builder.Entity<InvoiceRecord>(entity =>
        {
            entity.ToTable("PoleInvoices");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaidAmount).HasPrecision(18, 2);
            entity.Property(x => x.IssuedOn).HasColumnType("date");
            entity.HasIndex(x => x.InvoiceNumber).IsUnique();
        });
        builder.Entity<InsuranceClaimRecord>(entity =>
        {
            entity.ToTable("PoleInsuranceClaims");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InvoiceRecord>().WithMany().HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.RequestedAmount).HasPrecision(18, 2);
            entity.Property(x => x.ReimbursedAmount).HasPrecision(18, 2);
            entity.Property(x => x.SubmittedOn).HasColumnType("date");
            entity.HasIndex(x => x.ClaimReference).IsUnique();
        });
        builder.Entity<ShiftRecord>(entity =>
        {
            entity.ToTable("PoleShifts");
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Status);
            entity.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffProfile>().WithMany().HasForeignKey(x => x.StaffProfileId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}