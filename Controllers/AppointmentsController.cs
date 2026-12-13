using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Secretary + "," + ClinicRoles.Doctor + "," + ClinicRoles.MedicalAssistant)]
public sealed class AppointmentsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? date)
    {
        IQueryable<Appointment> query = db.Appointments.AsNoTracking().Include(a => a.Patient).Include(a => a.Doctor);
        if (User.IsInRole(ClinicRoles.Doctor))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var doctorId = userId is null ? null : await db.StaffProfiles
                .Where(profile => profile.UserId == userId).Select(profile => profile.DoctorId).FirstOrDefaultAsync();
            if (doctorId is null) return Forbid();
            query = query.Where(appointment => appointment.DoctorId == doctorId.Value);
        }
        if (date.HasValue)
        {
            var day = date.Value.Date;
            query = query.Where(a => a.StartsAt >= day && a.StartsAt < day.AddDays(1));
        }
        ViewData["Date"] = date?.ToString("yyyy-MM-dd");
        return View(await query.OrderBy(a => a.StartsAt).ToListAsync());
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public async Task<IActionResult> Create()
    {
        await PopulateLists();
        return View("Form", new Appointment { StartsAt = DateTime.Today.AddHours(9) });
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (await SlotIsTaken(appointment))
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce médecin a déjà un rendez-vous à ce créneau.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
        appointment.Status = AppointmentStatus.Planned;
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();
        TempData["Success"] = "Le rendez-vous a été planifié.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();
        await PopulateLists(appointment.PatientId, appointment.DoctorId);
        return View("Form", appointment);
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.Id) return BadRequest();
        if (await SlotIsTaken(appointment, id))
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce médecin a déjà un rendez-vous à ce créneau.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
        var existing = await db.Appointments.FindAsync(id);
        if (existing is null) return NotFound();
        existing.PatientId = appointment.PatientId;
        existing.DoctorId = appointment.DoctorId;
        existing.StartsAt = appointment.StartsAt;
        existing.Reason = appointment.Reason;
        await db.SaveChangesAsync();
        TempData["Success"] = "Le rendez-vous a été mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var appointment = await db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();
        appointment.Status = AppointmentStatus.Cancelled;
        await db.SaveChangesAsync();
        TempData["Success"] = "Le rendez-vous a été annulé.";
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> SlotIsTaken(Appointment a, int? excludeId = null) => db.Appointments.AnyAsync(x =>
        x.DoctorId == a.DoctorId && x.StartsAt == a.StartsAt && x.Id != excludeId &&
        x.Status != AppointmentStatus.Cancelled && x.Status != AppointmentStatus.Missed);

    private async Task PopulateLists(int? patientId = null, int? doctorId = null)
    {
        ViewBag.Patients = new SelectList(await db.Patients.OrderBy(p => p.LastName).ToListAsync(), "Id", "LastName", patientId);
        ViewBag.Doctors = new SelectList(await db.Doctors.Where(d => d.IsActive).OrderBy(d => d.LastName).ToListAsync(), "Id", "LastName", doctorId);
    }
}
