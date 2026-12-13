namespace Gestion_De_Clinique.Data;

public static class ClinicRoles
{
    public const string Secretary = "Secrétaire";
    public const string Doctor = "Médecin";
    public const string Administrator = "Administrateur";
    public const string MedicalAssistant = "Assistant médical";
    public static readonly string[] StaffRoles = [Secretary, Doctor, MedicalAssistant];
    public static readonly string[] All = [Administrator, Doctor, Secretary, MedicalAssistant];
}
