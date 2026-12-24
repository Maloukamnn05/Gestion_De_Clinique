using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.DoctorRoles)]
public sealed class ConsultationsController(ClinicDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Create(int appointmentId)
    {
        var appointment = await db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).FirstOrDefaultAsync(a => a.Id == appointmentId);
        if (appointment is null) return NotFound();
        if (appointment.DoctorId != await CurrentDoctorIdAsync()) return Forbid();
        if (await db.Consultations.AnyAsync(c => c.AppointmentId == appointmentId))
            return RedirectToAction("Details", "MedicalRecords", new { patientId = appointment.PatientId });
        ViewBag.Appointment = appointment;
        return View(new Consultation { AppointmentId = appointmentId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Consultation consultation)
    {
        var appointment = await db.Appointments.Include(a => a.Patient).FirstOrDefaultAsync(a => a.Id == consultation.AppointmentId);
        if (appointment is null) return NotFound();
        if (appointment.DoctorId != await CurrentDoctorIdAsync()) return Forbid();
        if (await db.Consultations.AnyAsync(c => c.AppointmentId == consultation.AppointmentId))
            ModelState.AddModelError(string.Empty, "Une consultation existe déjà pour ce rendez-vous.");
        if (!ModelState.IsValid)
        {
            ViewBag.Appointment = appointment;
            return View(consultation);
        }
        consultation.CreatedAtUtc = DateTime.UtcNow;
        appointment.Status = AppointmentStatus.Completed;
        db.Consultations.Add(consultation);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.GetBaseException() is SqlException { Number: 2601 or 2627 })
        {
            db.Entry(consultation).State = EntityState.Detached;
            ModelState.AddModelError(string.Empty, "Un compte rendu vient déjà d’être enregistré pour ce rendez-vous.");
            ViewBag.Appointment = appointment;
            return View(consultation);
        }
        TempData["Success"] = "Le compte rendu de consultation a été enregistré.";
        return RedirectToAction("Details", "MedicalRecords", new { patientId = appointment.PatientId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var consultation = await db.Consultations.Include(c => c.Appointment).FirstOrDefaultAsync(c => c.Id == id);
        if (consultation is null) return NotFound();
        if (consultation.Appointment?.DoctorId != await CurrentDoctorIdAsync()) return Forbid();
        return View(consultation);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Consultation form)
    {
        if (id != form.Id) return BadRequest();
        var consultation = await db.Consultations.Include(c => c.Appointment).FirstOrDefaultAsync(c => c.Id == id);
        if (consultation is null) return NotFound();
        if (consultation.Appointment?.DoctorId != await CurrentDoctorIdAsync()) return Forbid();
        if (!ModelState.IsValid)
        {
            form.Appointment = consultation.Appointment;
            return View(form);
        }
        consultation.Observations = form.Observations;
        consultation.Diagnosis = form.Diagnosis;
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "MedicalRecords", new { patientId = consultation.Appointment!.PatientId });
    }

    private async Task<int?> CurrentDoctorIdAsync()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return null;
        return await db.StaffProfiles.Where(profile => profile.UserId == userId && profile.IsActive)
            .Select(profile => profile.DoctorId).FirstOrDefaultAsync();
    }
}
