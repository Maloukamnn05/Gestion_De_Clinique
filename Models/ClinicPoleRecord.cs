using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public sealed class ClinicPoleRecord
{
    [Key, StringLength(30)]
    public string Code { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Description { get; set; }
}
