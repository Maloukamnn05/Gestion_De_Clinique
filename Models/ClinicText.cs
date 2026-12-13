namespace Gestion_De_Clinique.Models;

public static class ClinicText
{
    public static string AppointmentStatusLabel(AppointmentStatus status) => status switch
    {
        AppointmentStatus.Planned => "Planifié",
        AppointmentStatus.Confirmed => "Confirmé",
        AppointmentStatus.Completed => "Réalisé",
        AppointmentStatus.Cancelled => "Annulé",
        AppointmentStatus.Missed => "Absent",
        _ => status.ToString()
    };
}
