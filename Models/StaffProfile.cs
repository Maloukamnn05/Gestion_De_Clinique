using System.ComponentModel.DataAnnotations;
using Gestion_De_Clinique.Data;

namespace Gestion_De_Clinique.Models;

public sealed class StaffProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ClinicUser? User { get; set; }

    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    public DateOnly JoinedAt { get; set; }

    [Required, StringLength(30)]
    public string ContractType { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Specialty { get; set; }

    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public bool IsActive { get; set; } = true;
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}

public static class ClinicContractTypes
{
    public const string Permanent = "CDI";
    public const string FixedTerm = "CDD";
    public const string Replacement = "Remplacement";
    public const string Internship = "Stage";
    public const string PartTime = "Temps partiel";
    public static readonly string[] All = [Permanent, FixedTerm, Replacement, Internship, PartTime];
}
