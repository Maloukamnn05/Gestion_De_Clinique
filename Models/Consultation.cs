using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public class Consultation
{
    public int Id { get; set; }

    [Required]
    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    [StringLength(2000)]
    public string? Observations { get; set; }

    [StringLength(2000)]
    public string? Diagnosis { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
