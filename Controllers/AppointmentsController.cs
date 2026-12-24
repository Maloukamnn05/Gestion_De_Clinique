using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.ClinicalRoles)]
public sealed class AppointmentsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? date, AppointmentStatus? status)
    {
        IQueryable<Appointment> query = db.Appointments.AsNoTracking().Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Consultation);
        if (ClinicRoles.IsDoctor(User))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var doctorId = userId is null ? null : await db.StaffProfiles
                .Where(profile => profile.UserId == userId && profile.IsActive).Select(profile => profile.DoctorId).FirstOrDefaultAsync();
            if (doctorId is null) return Forbid();
            query = query.Where(appointment => appointment.DoctorId == doctorId.Value);
        }
        if (date.HasValue)
        {
            var day = date.Value.Date;
            query = query.Where(a => a.StartsAt >= day && a.StartsAt < day.AddDays(1));
        }
        if (status.HasValue)
            query = query.Where(appointment => appointment.Status == status.Value);
        ViewData["Date"] = date?.ToString("yyyy-MM-dd");
        ViewData["SelectedStatus"] = status?.ToString();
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
        await ValidateReferences(appointment);
        ValidateAppointmentDate(appointment);
        if (await SlotIsTaken(appointment))
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce médecin a déjà un rendez-vous à ce créneau.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
        appointment.Status = AppointmentStatus.Planned;
        db.Appointments.Add(appointment);
        await NotificationsService.AppointmentChanged(db, appointment.DoctorId, "Un rendez-vous a été planifié dans votre agenda.");
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce créneau vient d’être réservé. Choisissez une autre date ou heure.");
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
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
        await ValidateReferences(appointment);
        ValidateAppointmentDate(appointment);
        if (await SlotIsTaken(appointment, id))
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce médecin a déjà un rendez-vous à ce créneau.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
        var existing = await db.Appointments.FindAsync(id);
        if (existing is null) return NotFound();
        var oldDoctorId = existing.DoctorId;
        existing.PatientId = appointment.PatientId;
        existing.DoctorId = appointment.DoctorId;
        existing.StartsAt = appointment.StartsAt;
        existing.Reason = appointment.Reason;
        await NotificationsService.AppointmentChanged(db, existing.DoctorId, "Un rendez-vous de votre agenda a été modifié.");
        if (oldDoctorId != existing.DoctorId) await NotificationsService.AppointmentChanged(db, oldDoctorId, "Un rendez-vous a été réattribué.");
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ModelState.AddModelError(nameof(appointment.StartsAt), "Ce créneau vient d’être réservé. Choisissez une autre date ou heure.");
            await PopulateLists(appointment.PatientId, appointment.DoctorId);
            return View("Form", appointment);
        }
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
        await NotificationsService.AppointmentChanged(db, appointment.DoctorId, "Un rendez-vous de votre agenda a été annulé.");
        await db.SaveChangesAsync();
        TempData["Success"] = "Le rendez-vous a été annulé.";
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> SlotIsTaken(Appointment a, int? excludeId = null) => db.Appointments.AnyAsync(x =>
        x.DoctorId == a.DoctorId && x.StartsAt == a.StartsAt && x.Id != excludeId &&
        x.Status != AppointmentStatus.Cancelled && x.Status != AppointmentStatus.Missed);

    private void ValidateAppointmentDate(Appointment appointment)
    {
        if (appointment.StartsAt <= DateTime.Now)
            ModelState.AddModelError(nameof(appointment.StartsAt), "La date et l’heure du rendez-vous doivent être dans le futur.");
    }

    private async Task ValidateReferences(Appointment appointment)
    {
        if (!await db.Patients.AnyAsync(patient => patient.Id == appointment.PatientId))
            ModelState.AddModelError(nameof(appointment.PatientId), "Sélectionnez un patient existant.");
        if (!await db.Doctors.AnyAsync(doctor => doctor.Id == appointment.DoctorId && doctor.IsActive))
            ModelState.AddModelError(nameof(appointment.DoctorId), "Sélectionnez un médecin actif.");
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException { Number: 2601 or 2627 };

    private async Task PopulateLists(int? patientId = null, int? doctorId = null)
    {
        var patients = await db.Patients.AsNoTracking().OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToListAsync();
        var doctors = await db.Doctors.AsNoTracking().Where(d => d.IsActive).OrderBy(d => d.LastName).ThenBy(d => d.FirstName).ToListAsync();
        ViewBag.Patients = patients.Select(patient => new SelectListItem
        {
            Value = patient.Id.ToString(),
            Text = $"{patient.LastName} {patient.FirstName}{(patient.BirthDate.HasValue ? $" · {patient.BirthDate.Value:dd/MM/yyyy}" : string.Empty)}",
            Selected = patient.Id == patientId
        });
        ViewBag.Doctors = doctors.Select(doctor => new SelectListItem
        {
            Value = doctor.Id.ToString(),
            Text = $"Dr {doctor.FirstName} {doctor.LastName} — {doctor.Specialty}",
            Selected = doctor.Id == doctorId
        });
    }
}
