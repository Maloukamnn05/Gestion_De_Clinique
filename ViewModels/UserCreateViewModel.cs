using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.ViewModels;

public sealed class UserCreateViewModel
{
    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(10), DataType(DataType.Password)]
    public string TemporaryPassword { get; set; } = string.Empty;

    [Required]
    public string Pole { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly JoinedAt { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public string ContractType { get; set; } = "CDI";

    [StringLength(120)]
    public string? Specialty { get; set; }
}
