using Microsoft.AspNetCore.Identity;

namespace Gestion_De_Clinique.Data;

public sealed class ClinicUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; }
}
