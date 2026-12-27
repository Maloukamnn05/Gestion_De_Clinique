using Gestion_De_Clinique.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.MedicalRecordRoles)]
public sealed class MedicalRecordsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Gestion_De_Clinique.Models.Patient> query = db.Patients.AsNoTracking();
        if (ClinicRoles.IsDoctor(User))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var doctor = await db.StaffProfiles.Where(s => s.UserId == userId && s.IsActive).Select(s => s.DoctorId).FirstOrDefaultAsync();
            if (doctor is null) return Forbid();
            query = query.Where(p => p.Appointments.Any(a => a.DoctorId == doctor));
        }
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search)
                || (p.Phone != null && p.Phone.Contains(search)) || (p.Email != null && p.Email.Contains(search)));
        ViewData["Search"] = search;
        return View(await query.OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToListAsync());
    }

    public async Task<IActionResult> Details(int patientId)
    {
        if (ClinicRoles.IsDoctor(User))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var doctor = await db.StaffProfiles.Where(s => s.UserId == userId && s.IsActive).Select(s => s.DoctorId).FirstOrDefaultAsync();
            if (doctor is null || !await db.Appointments.AnyAsync(a => a.PatientId == patientId && a.DoctorId == doctor)) return Forbid();
        }
        var patient = await db.Patients.AsNoTracking()
            .Include(p => p.Appointments).ThenInclude(a => a.Doctor)
            .Include(p => p.Appointments).ThenInclude(a => a.Consultation)
            .FirstOrDefaultAsync(p => p.Id == patientId);
        return patient is null ? NotFound() : View(patient);
    }
}
