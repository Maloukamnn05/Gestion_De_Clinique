using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Secretary + "," + ClinicRoles.Doctor + "," + ClinicRoles.MedicalAssistant)]
public sealed class PatientsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Patient> query = db.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search) || (p.Phone != null && p.Phone.Contains(search)));
        ViewData["Search"] = search;
        return View(await query.OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var patient = await db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return patient is null ? NotFound() : RedirectToAction("Details", "MedicalRecords", new { patientId = id });
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public IActionResult Create() => View("Form", new Patient());

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)
            return View("Form", patient);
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
        db.Patients.Update(patient);
        await db.SaveChangesAsync();
        TempData["Success"] = "Le dossier administratif du patient a été mis à jour.";
        return RedirectToAction(nameof(Index));
    }
}
