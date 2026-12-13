using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required, DataType(DataType.DateTime)]
    public DateTime StartsAt { get; set; }

    [Required, StringLength(250)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;

    public Consultation? Consultation { get; set; }
}

public enum AppointmentStatus
{
    Planned,
    Confirmed,
    Completed,
    Cancelled,
    Missed
}
