using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public sealed class AttendanceRecord
{
    public int Id { get; set; }

    [Required]
    public int StaffProfileId { get; set; }
    public StaffProfile? StaffProfile { get; set; }

    public DateOnly AttendanceDate { get; set; }
    public TimeOnly? CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [StringLength(400)]
    public string? Note { get; set; }
}

public enum AttendanceStatus
{
    Present,
    Late,
    Absent,
    Leave
}
