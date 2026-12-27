using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize]
public sealed class PolesController(ClinicDbContext db) : Controller
{
    private bool Manage => User.IsInRole(ClinicRoles.Administrator);
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var allowed = Manage || User.IsInRole(ClinicRoles.GeneralDirector) ? ClinicPoles.All : ClinicPoles.ForUser(User).ToArray();
        var records = await db.Set<ClinicPoleRecord>().AsNoTracking().ToListAsync();
        ViewData["Manage"] = Manage;
        return View(allowed.Select(p => new PoleOverview(p, records.FirstOrDefault(r => r.Code == p.Code)?.Description,
            OperationCatalog.All.Where(m => m.Pole == p.Code && m.CanRead(User)).ToArray())).ToList());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, string? description)
    {
        if (!Manage) return Forbid();
        if (!ClinicPoles.All.Any(p => p.Code == code)) return NotFound();
        var pole = await db.Set<ClinicPoleRecord>().FindAsync(code);
        if (pole is null) return NotFound();
        if (description?.Length > 500) return BadRequest();
        pole.Description = description?.Trim();
        await db.SaveChangesAsync();
        TempData["Success"] = "Description du pôle enregistrée.";
        return RedirectToAction(nameof(Index));
    }
}

public sealed record PoleOverview(PoleDefinition Definition, string? Description, OperationDefinition[] Modules);
