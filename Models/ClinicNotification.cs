using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public sealed class ClinicNotification
{
    public long Id { get; set; }
    [Required, StringLength(450)] public string UserId { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Message { get; set; } = string.Empty;
    [StringLength(50)] public string? ModuleKey { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
