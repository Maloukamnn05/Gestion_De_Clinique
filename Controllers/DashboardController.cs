using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

public sealed class DashboardController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(ClinicRoles.Administrator))
            return RedirectToAction("Index", "AdminDashboard");

        if (User.IsInRole(ClinicRoles.GeneralDirector))
            return RedirectToAction("Index", "Statistics");

        if (!ClinicRoles.IsDoctor(User) && !ClinicRoles.IsCare(User) && !User.IsInRole(ClinicRoles.Secretary))
            return View("Pole", OperationCatalog.All.Where(m => m.CanRead(User)).ToArray());

        var today = DateTime.Today;
        var isDoctor = ClinicRoles.IsDoctor(User);
        var isSecretary = User.IsInRole(ClinicRoles.Secretary);
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var doctorId = isDoctor && userId is not null
            ? await db.StaffProfiles.Where(profile => profile.UserId == userId && profile.IsActive).Select(profile => profile.DoctorId).FirstOrDefaultAsync()
            : null;

        if (isDoctor && doctorId is null)
        {
            TempData["Error"] = "Aucun profil médecin n’est associé à ce compte. Contactez l’administrateur.";
            return View("Doctor", new DashboardViewModel());
        }

        IQueryable<Appointment> appointmentQuery = db.Appointments.AsNoTracking();
        if (doctorId.HasValue)
            appointmentQuery = appointmentQuery.Where(appointment => appointment.DoctorId == doctorId.Value);

        var model = new DashboardViewModel
        {
            PatientCount = await db.Patients.CountAsync(),
            DoctorCount = await db.Doctors.CountAsync(d => d.IsActive),
            TodayAppointmentCount = await appointmentQuery.CountAsync(a => a.StartsAt >= today && a.StartsAt < today.AddDays(1) && a.Status != AppointmentStatus.Cancelled),
            ConsultationCount = doctorId.HasValue
                ? await db.Consultations.CountAsync(c => c.Appointment!.DoctorId == doctorId.Value)
                : await db.Consultations.CountAsync(),
            UpcomingAppointments = await appointmentQuery.Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Consultation)
                .Where(a => a.StartsAt >= DateTime.Now && a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Missed)
                .OrderBy(a => a.StartsAt).Take(8).ToListAsync(),
            RecentPatients = isSecretary || ClinicRoles.IsCare(User)
                ? await db.Patients.AsNoTracking().OrderByDescending(patient => patient.CreatedAtUtc).Take(6).ToListAsync()
                : []
        };

        if (isDoctor)
            return View("Doctor", model);
        if (isSecretary)
            return View("Secretary", model);
        return View("Nurse", model);
    }
}
