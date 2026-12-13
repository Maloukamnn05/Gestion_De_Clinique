using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Doctor)]
public sealed class ConsultationsController(ClinicDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Create(int appointmentId)
    {
        var appointment = await db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).FirstOrDefaultAsync(a => a.Id == appointmentId);
        if (appointment is null) return NotFound();
        if (await db.Consultations.AnyAsync(c => c.AppointmentId == appointmentId))
            return RedirectToAction("Details", "MedicalRecords", new { patientId = appointment.PatientId });
        ViewBag.Appointment = appointment;
        return View(new Consultation { AppointmentId = appointmentId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Consultation consultation)
    {
        if (await db.Consultations.AnyAsync(c => c.AppointmentId == consultation.AppointmentId))
            ModelState.AddModelError(string.Empty, "Une consultation existe déjà pour ce rendez-vous.");
        var appointment = await db.Appointments.Include(a => a.Patient).FirstOrDefaultAsync(a => a.Id == consultation.AppointmentId);
        if (appointment is null) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Appointment = appointment;
            return View(consultation);
        }
        consultation.CreatedAtUtc = DateTime.UtcNow;
        appointment.Status = AppointmentStatus.Completed;
        db.Consultations.Add(consultation);
        await db.SaveChangesAsync();
        TempData["Success"] = "Le compte rendu de consultation a été enregistré.";
        return RedirectToAction("Details", "MedicalRecords", new { patientId = appointment.PatientId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var consultation = await db.Consultations.Include(c => c.Appointment).FirstOrDefaultAsync(c => c.Id == id);
        return consultation is null ? NotFound() : View(consultation);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Consultation form)
    {
        if (id != form.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            form.Appointment = await db.Appointments.FindAsync(form.AppointmentId);
            return View(form);
        }
        var consultation = await db.Consultations.Include(c => c.Appointment).FirstOrDefaultAsync(c => c.Id == id);
        if (consultation is null) return NotFound();
        consultation.Observations = form.Observations;
        consultation.Diagnosis = form.Diagnosis;
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "MedicalRecords", new { patientId = consultation.Appointment!.PatientId });
    }
}
