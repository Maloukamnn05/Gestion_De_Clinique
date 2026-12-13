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

        var today = DateTime.Today;
        var model = new DashboardViewModel
        {
            PatientCount = await db.Patients.CountAsync(),
            DoctorCount = await db.Doctors.CountAsync(d => d.IsActive),
            TodayAppointmentCount = await db.Appointments.CountAsync(a => a.StartsAt >= today && a.StartsAt < today.AddDays(1)),
            ConsultationCount = await db.Consultations.CountAsync(),
            UpcomingAppointments = await db.Appointments.Include(a => a.Patient).Include(a => a.Doctor)
                .Where(a => a.StartsAt >= DateTime.Now && a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.Missed)
                .OrderBy(a => a.StartsAt).Take(6).ToListAsync()
        };
        return View(model);
    }
}
