using System.ComponentModel.DataAnnotations;
using Gestion_De_Clinique.Models;

namespace Gestion_De_Clinique.ViewModels;

public sealed class ProfileViewModel
{
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    public string[] Roles { get; set; } = [];
    public string[] Poles { get; set; } = [];
    public StaffProfile? Staff { get; set; }
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
}
