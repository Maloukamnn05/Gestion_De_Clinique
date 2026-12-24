using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Secretary + "," + ClinicRoles.Doctor + "," + ClinicRoles.MedicalAssistant)]
public sealed class DoctorsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Doctor> query = db.Doctors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.FirstName.Contains(search) || d.LastName.Contains(search) || d.Specialty.Contains(search));
        ViewData["Search"] = search;
        return View(await query.OrderBy(d => d.LastName).ThenBy(d => d.FirstName).ToListAsync());
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public IActionResult Create() => View("Form", new Doctor());

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor doctor)
    {
        if (!ModelState.IsValid) return View("Form", doctor);
        db.Doctors.Add(doctor);
        await db.SaveChangesAsync();
        TempData["Success"] = "Le médecin a été ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await db.Doctors.FindAsync(id);
        return doctor is null ? NotFound() : View("Form", doctor);
    }

    [Authorize(Roles = ClinicRoles.Secretary)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doctor doctor)
    {
        if (id != doctor.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", doctor);
        var existing = await db.Doctors.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FirstName = doctor.FirstName;
        existing.LastName = doctor.LastName;
        existing.Specialty = doctor.Specialty;
        existing.Phone = doctor.Phone;
        existing.Email = doctor.Email;
        existing.IsActive = doctor.IsActive;
        await db.SaveChangesAsync();
        TempData["Success"] = "La fiche du médecin a été mise à jour.";
        return RedirectToAction(nameof(Index));
    }
}
