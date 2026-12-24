using System.Security.Claims;

namespace Gestion_De_Clinique.Data;

public static class ClinicRoles
{
    public const string Secretary = "Secrétaire";
    public const string Doctor = "Médecin";
    public const string Administrator = "Administrateur";
    public const string MedicalAssistant = "Assistant médical";
    public const string AdministrativeDirector = "Directeur administratif";
    public const string HumanResources = "Responsable RH";
    public const string GeneralDirector = "Directeur général";
    public const string Accountant = "Comptable";
    public const string FinancialDirector = "Directeur financier";
    public const string BillingManager = "Responsable facturation";
    public const string InsuranceManager = "Responsable mutuelles";
    public const string MedicalDirector = "Directeur médical";
    public const string GeneralPractitioner = "Médecin généraliste";
    public const string Specialist = "Médecin spécialiste";
    public const string ChiefDoctor = "Médecin-chef";
    public const string Patient = "Patient";
    public const string StockManager = "Gestionnaire de stock";
    public const string Maintenance = "Maintenance et hygiène";
    public const string Pharmacist = "Pharmacien";
    public const string TechnicalDirector = "Responsable des services techniques";
    public const string ITManager = "Responsable informatique";
    public const string Nurse = "Infirmier";
    public const string CareManager = "Responsable des soins";

    public const string DoctorRoles = Doctor + "," + GeneralPractitioner + "," + Specialist + "," + ChiefDoctor + "," + MedicalDirector;
    public const string CareRoles = MedicalAssistant + "," + Nurse + "," + CareManager;
    public const string ClinicalRoles = Secretary + "," + DoctorRoles + "," + CareRoles;
    public const string HrRoles = Administrator + "," + AdministrativeDirector + "," + HumanResources;
    public static readonly string[] Doctors = DoctorRoles.Split(',');
    public static readonly string[] Care = CareRoles.Split(',');
    public static readonly string[] All = ClinicPoles.All.SelectMany(p => p.Roles).ToArray();
    public static readonly string[] StaffRoles = All.Where(r => r != Administrator && r != Patient).ToArray();
    public static bool IsDoctor(ClaimsPrincipal user) => Doctors.Any(user.IsInRole);
    public static bool IsCare(ClaimsPrincipal user) => Care.Any(user.IsInRole);
}

public sealed record PoleDefinition(string Code, string Name, string Icon, string[] Roles);
public static class ClinicPoles
{
    public static readonly PoleDefinition[] All =
    [
        new("administration", "Pôle administratif", "♙", [ClinicRoles.Administrator, ClinicRoles.AdministrativeDirector, ClinicRoles.HumanResources, ClinicRoles.Secretary]),
        new("direction", "Pôle direction", "⌂", [ClinicRoles.GeneralDirector]),
        new("medecine", "Pôle médical", "✚", [ClinicRoles.MedicalDirector, ClinicRoles.Doctor, ClinicRoles.GeneralPractitioner, ClinicRoles.Specialist, ClinicRoles.ChiefDoctor]),
        new("soins", "Pôle des soins", "✚", [ClinicRoles.MedicalAssistant, ClinicRoles.Nurse, ClinicRoles.CareManager]),
        new("finances", "Pôle financier", "▤", [ClinicRoles.Accountant, ClinicRoles.FinancialDirector, ClinicRoles.BillingManager, ClinicRoles.InsuranceManager]),
        new("technique", "Pôle médico-technique", "⚙", [ClinicRoles.StockManager, ClinicRoles.Maintenance, ClinicRoles.Pharmacist, ClinicRoles.TechnicalDirector, ClinicRoles.ITManager]),
        new("patients", "Espace patients", "◎", [ClinicRoles.Patient])
    ];
    public static IEnumerable<PoleDefinition> ForUser(ClaimsPrincipal user) => All.Where(p => p.Roles.Any(user.IsInRole));
    public static string ForRole(string role) => All.FirstOrDefault(p => p.Roles.Contains(role))?.Name ?? "Non affecté";
}
