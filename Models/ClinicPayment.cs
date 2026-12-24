using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.Models;

public sealed class ClinicPayment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    [Required, StringLength(80)] public string Reference { get; set; } = "";
    [Required, StringLength(30)] public string Method { get; set; } = "";
    [Required, StringLength(450)] public string RecordedByUserId { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
}
