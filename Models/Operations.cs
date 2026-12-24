using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public interface IOperationRecord
{
    int Id { get; set; }
    string Status { get; set; }
    string CreatedByUserId { get; set; }
    DateTime CreatedAtUtc { get; set; }
    DateTime UpdatedAtUtc { get; set; }
    byte[] RowVersion { get; set; }
}

public sealed class PrescriptionRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Range(1, int.MaxValue)] public int DoctorId { get; set; }
    [Required, StringLength(160)] public string Medication { get; set; } = string.Empty;
    [Required, StringLength(1500)] public string Directions { get; set; } = string.Empty;
    public DateTime IssuedOn { get; set; }
}

public sealed class HospitalizationRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Range(1, int.MaxValue)] public int BedId { get; set; }
    public DateTime AdmittedAt { get; set; }
    public DateTime? DischargedAt { get; set; }
    [StringLength(500)] public string? Reason { get; set; }
}

public sealed class BedRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Required, StringLength(160)] public string RoomNumber { get; set; } = string.Empty;
    [Required, StringLength(160)] public string BedNumber { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Ward { get; set; } = string.Empty;
    [Required, StringLength(15)] public string BedType { get; set; } = string.Empty;
}

public sealed class EmergencyRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    public DateTime ArrivedAt { get; set; }
    [Required, StringLength(11)] public string Priority { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Reason { get; set; } = string.Empty;
    [StringLength(160)] public string? Orientation { get; set; }
}

public sealed class LabExamRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Required, StringLength(160)] public string ExamName { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    [StringLength(100)] public string? SampleReference { get; set; }
    [StringLength(1500)] public string? Result { get; set; }
}

public sealed class ImagingRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Required, StringLength(160)] public string ExamName { get; set; } = string.Empty;
    public DateTime? ScheduledAt { get; set; }
    [StringLength(1500)] public string? Report { get; set; }
}

public sealed class DrugStockRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Required, StringLength(160)] public string Medication { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Batch { get; set; } = string.Empty;
    [Range(0, int.MaxValue)] public int Quantity { get; set; }
    [Range(0, int.MaxValue)] public int AlertThreshold { get; set; }
    public DateTime ExpiryDate { get; set; }
}

public sealed class SurgeryRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Range(1, int.MaxValue)] public int DoctorId { get; set; }
    [Required, StringLength(160)] public string Procedure { get; set; } = string.Empty;
    [Required, StringLength(160)] public string OperatingRoom { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
}

public sealed class EquipmentRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Required, StringLength(160)] public string AssetCode { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Location { get; set; } = string.Empty;
    public DateTime? LastMaintenance { get; set; }
    public DateTime? NextMaintenance { get; set; }
}

public sealed class SupplierOrderRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Required, StringLength(160)] public string SupplierName { get; set; } = string.Empty;
    [Required, StringLength(160)] public string OrderNumber { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Item { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal TotalAmount { get; set; }
    public DateTime OrderedOn { get; set; }
    [StringLength(200)] public string? Contact { get; set; }
}

public sealed class InvoiceRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Required, StringLength(160)] public string InvoiceNumber { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Description { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal TotalAmount { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal PaidAmount { get; set; }
    public DateTime IssuedOn { get; set; }
}

public sealed class InsuranceClaimRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Range(1, int.MaxValue)] public int InvoiceId { get; set; }
    [Required, StringLength(160)] public string Insurer { get; set; } = string.Empty;
    [Required, StringLength(160)] public string ClaimReference { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal RequestedAmount { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal ReimbursedAmount { get; set; }
    public DateTime? SubmittedOn { get; set; }
}

public sealed class ShiftRecord : IOperationRecord
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Status { get; set; } = string.Empty;
    [Required, StringLength(450)] public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    [Range(1, int.MaxValue)] public int StaffProfileId { get; set; }
    [Required, StringLength(10)] public string ShiftType { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    [StringLength(160)] public string? Location { get; set; }
}
