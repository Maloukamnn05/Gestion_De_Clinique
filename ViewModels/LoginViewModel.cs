using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.ViewModels;

public sealed class LoginViewModel
{
    [Required]
    public string SelectedRole { get; set; } = ClinicRoleOptions.Doctor;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public static class ClinicRoleOptions
{
    public const string Administrator = "Administrateur";
    public const string Secretary = "Secrétaire";
    public const string Doctor = "Médecin";
    public const string MedicalAssistant = "Assistant médical";
    public static readonly string[] All = [Administrator, Secretary, Doctor, MedicalAssistant];
}
