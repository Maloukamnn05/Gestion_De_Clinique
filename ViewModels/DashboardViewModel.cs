using Gestion_De_Clinique.Models;

namespace Gestion_De_Clinique.ViewModels;

public sealed class DashboardViewModel
{
    public int PatientCount { get; init; }
    public int DoctorCount { get; init; }
    public int TodayAppointmentCount { get; init; }
    public int ConsultationCount { get; init; }
    public IReadOnlyList<Appointment> UpcomingAppointments { get; init; } = [];
    public IReadOnlyList<Patient> RecentPatients { get; init; } = [];
}
