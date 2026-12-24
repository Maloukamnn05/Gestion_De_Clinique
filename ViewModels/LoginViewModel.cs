using System.ComponentModel.DataAnnotations;

namespace Gestion_De_Clinique.ViewModels;

public sealed class LoginViewModel
{
    [Required]
    public string SelectedPole { get; set; } = string.Empty;

    [Required]
    public string SelectedRole { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public static class ClinicRoleOptions
{
    public static readonly string[] All = Gestion_De_Clinique.Data.ClinicRoles.All;
}
