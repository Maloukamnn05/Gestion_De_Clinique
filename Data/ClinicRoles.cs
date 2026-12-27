using System.Security.Claims;

namespace Gestion_De_Clinique.Data;

public static class ClinicRoles
{
    public const string Administrator = "Administrateur";
    public const string GeneralDirector = "Directeur général";
    public const string Secretary = "Secrétaire d'accueil";
    public const string Nurse = "Infirmière";
    public const string Doctor = "Médecin";
    public const string Accountant = "Comptable";

    public const string DoctorRoles = Doctor;
    public const string CareRoles = Nurse;
    public const string ClinicalRoles = Secretary + "," + Doctor + "," + Nurse;
    public const string MedicalRecordRoles = Doctor + "," + Nurse;
    public const string HrRoles = Administrator;
    public static readonly string[] Doctors = [Doctor];
    public static readonly string[] Care = [Nurse];
    public static readonly string[] All = [Administrator, GeneralDirector, Secretary, Nurse, Doctor, Accountant];
    public static readonly string[] StaffRoles = All.Where(r => r != Administrator).ToArray();
    public static bool IsDoctor(ClaimsPrincipal user) => user.IsInRole(Doctor);
    public static bool IsCare(ClaimsPrincipal user) => user.IsInRole(Nurse);
    public static bool HasSingleRole(IEnumerable<string> roles)
    {
        var assigned = roles.Distinct(StringComparer.Ordinal).ToArray();
        return assigned.Length == 1 && All.Contains(assigned[0]);
    }
}

public sealed record PoleDefinition(string Code, string Name, string Icon, string[] Roles);

public static class ClinicPoles
{
    public static readonly PoleDefinition[] All =
    [
        new("administration", "Administration et accueil", "♙", [ClinicRoles.Administrator, ClinicRoles.Secretary]),
        new("direction", "Direction", "◇", [ClinicRoles.GeneralDirector]),
        new("medecine", "Médecine", "✚", [ClinicRoles.Doctor]),
        new("soins", "Soins", "✚", [ClinicRoles.Nurse]),
        new("finances", "Finances", "▤", [ClinicRoles.Accountant])
    ];
    public static bool IsValidSelection(string? code, string? role) => All.Any(p => p.Code == code && p.Roles.Contains(role));
    public static IEnumerable<PoleDefinition> ForUser(ClaimsPrincipal user) => All.Where(p => p.Roles.Any(user.IsInRole));
    public static string ForRole(string role) => All.FirstOrDefault(p => p.Roles.Contains(role))?.Name ?? "Non affecté";
}
