using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.ClinicalRoles)]
public sealed class PatientsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Patient> query = db.Patients.AsNoTracking();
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

    public async Task<IActionResult> Details(int id)
    {
        var patient = await db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (patient is null) return NotFound();
        if (User.IsInRole(ClinicRoles.Secretary)) return RedirectToAction(nameof(Edit), new { id });
        return RedirectToAction("Details", "MedicalRecords", new { patientId = id });
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public IActionResult Create() => View("Form", new Patient());

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)
            return View("Form", patient);
        patient.Id = 0;
        patient.CreatedAtUtc = DateTime.UtcNow;
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        TempData["Success"] = "Le dossier du patient a été créé.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await db.Patients.FindAsync(id);
        return patient is null ? NotFound() : View("Form", patient);
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Patient patient)
    {
        if (id != patient.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View("Form", patient);
        var existing = await db.Patients.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FirstName = patient.FirstName;
        existing.LastName = patient.LastName;
        existing.BirthDate = patient.BirthDate;
        existing.Phone = patient.Phone;
        existing.Email = patient.Email;
        existing.Address = patient.Address;
        existing.AdministrativeNotes = patient.AdministrativeNotes;
        await db.SaveChangesAsync();
        TempData["Success"] = "Le dossier administratif du patient a été mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (patient is null) return NotFound();
        ViewBag.HasAppointments = await db.Appointments.AnyAsync(a => a.PatientId == id);
        return View(patient);
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await db.Patients.FindAsync(id);
        if (patient is null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.PatientId == id))
        {
            TempData["Error"] = "Ce patient a un historique de rendez-vous. Il ne peut pas être supprimé afin de préserver les dossiers liés.";
            return RedirectToAction(nameof(Index));
        }

        db.Patients.Remove(patient);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "La fiche n’a pas été supprimée car un rendez-vous lui est désormais associé.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Success"] = "La fiche administrative du patient a été supprimée.";
        return RedirectToAction(nameof(Index));
    }
}
