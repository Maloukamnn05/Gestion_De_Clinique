using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Gestion_De_Clinique.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Administrator)]
public sealed class AttendanceController(ClinicDbContext db, UserManager<ClinicUser> users) : Controller
{
    public async Task<IActionResult> Index(DateOnly? date)
    {
        var attendanceDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var profiles = await db.StaffProfiles.AsNoTracking().Include(profile => profile.User)
            .Where(profile => profile.IsActive && profile.User != null
                && (!profile.User.LockoutEnd.HasValue || profile.User.LockoutEnd <= DateTimeOffset.UtcNow))
            .OrderBy(profile => profile.LastName).ThenBy(profile => profile.FirstName).ToListAsync();
        var profileIds = profiles.Select(profile => profile.Id).ToArray();
        var records = await db.AttendanceRecords.AsNoTracking()
            .Where(record => record.AttendanceDate == attendanceDate && profileIds.Contains(record.StaffProfileId))
            .ToDictionaryAsync(record => record.StaffProfileId);

        var model = new List<AttendanceListItem>();
        foreach (var profile in profiles)
        {
            var role = (await users.GetRolesAsync(profile.User!)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
            records.TryGetValue(profile.Id, out var record);
            model.Add(new AttendanceListItem
            {
                StaffProfileId = profile.Id,
                RecordId = record?.Id,
                Name = $"{profile.FirstName} {profile.LastName}",
                Email = profile.User!.Email ?? string.Empty,
                Role = role,
                Status = record is null ? "Non pointé" : AttendanceStatusLabel(record.Status),
                CheckIn = record?.CheckIn?.ToString("HH:mm"),
                CheckOut = record?.CheckOut?.ToString("HH:mm"),
                Note = record?.Note
            });
        }

        ViewData["AttendanceDate"] = attendanceDate;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Register(int? staffProfileId, DateOnly? date)
    {
        var attendanceDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var model = new AttendanceRegisterViewModel
        {
            StaffProfileId = staffProfileId ?? 0,
            AttendanceDate = attendanceDate,
            CheckIn = new TimeOnly(9, 0),
            Status = AttendanceStatus.Present
        };
        if (staffProfileId.HasValue)
        {
            var existing = await db.AttendanceRecords.FirstOrDefaultAsync(record =>
                record.StaffProfileId == staffProfileId && record.AttendanceDate == attendanceDate);
            if (existing is not null)
                return RedirectToAction(nameof(Edit), new { id = existing.Id });
        }
        await PopulateStaffAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(AttendanceRegisterViewModel model)
    {
        ViewData["AttendanceDate"] = model.AttendanceDate;
        await PopulateStaffAsync(model.StaffProfileId);
        var profile = await db.StaffProfiles.Include(item => item.User).FirstOrDefaultAsync(item => item.Id == model.StaffProfileId);
        if (profile is null || profile.User is null || !profile.IsActive)
            ModelState.AddModelError(nameof(model.StaffProfileId), "Sélectionnez un membre du personnel actif.");
        ValidateAttendance(model);
        if (await db.AttendanceRecords.AnyAsync(record => record.StaffProfileId == model.StaffProfileId && record.AttendanceDate == model.AttendanceDate))
            ModelState.AddModelError(string.Empty, "Un pointage existe déjà pour cette personne à cette date. Modifiez le pointage existant.");
        if (!ModelState.IsValid)
        {
            if (profile is not null)
            {
                model.StaffName = $"{profile.FirstName} {profile.LastName}";
                model.StaffRole = (await users.GetRolesAsync(profile.User!)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
            }
            return View(model);
        }

        var record = new AttendanceRecord
        {
            StaffProfileId = profile!.Id,
            AttendanceDate = model.AttendanceDate,
            CheckIn = model.Status is AttendanceStatus.Absent or AttendanceStatus.Leave ? null : model.CheckIn,
            CheckOut = model.Status is AttendanceStatus.Absent or AttendanceStatus.Leave ? null : model.CheckOut,
            Status = model.Status,
            Note = model.Note?.Trim()
        };
        db.AttendanceRecords.Add(record);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.GetBaseException() is SqlException { Number: 2601 or 2627 })
        {
            db.Entry(record).State = EntityState.Detached;
            ModelState.AddModelError(string.Empty, "Un pointage existe déjà pour cette personne et cette date. Ouvrez-le pour le modifier.");
            model.StaffName = $"{profile.FirstName} {profile.LastName}";
            model.StaffRole = (await users.GetRolesAsync(profile.User!)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
            return View(model);
        }
        TempData["Success"] = $"Le pointage de {profile.FirstName} {profile.LastName} a été enregistré.";
        return RedirectToAction(nameof(Index), new { date = model.AttendanceDate });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var record = await db.AttendanceRecords.Include(item => item.StaffProfile).ThenInclude(profile => profile!.User)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (record?.StaffProfile?.User is null) return NotFound();
        var role = (await users.GetRolesAsync(record.StaffProfile.User)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
        return View(new AttendanceRegisterViewModel
        {
            Id = record.Id,
            StaffProfileId = record.StaffProfileId,
            AttendanceDate = record.AttendanceDate,
            CheckIn = record.CheckIn,
            CheckOut = record.CheckOut,
            Status = record.Status,
            Note = record.Note,
            StaffName = $"{record.StaffProfile.FirstName} {record.StaffProfile.LastName}",
            StaffRole = role
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AttendanceRegisterViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var record = await db.AttendanceRecords.Include(item => item.StaffProfile).ThenInclude(profile => profile!.User)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (record?.StaffProfile?.User is null) return NotFound();
        model.StaffProfileId = record.StaffProfileId;
        ValidateAttendance(model);
        if (await db.AttendanceRecords.AnyAsync(record => record.Id != id && record.StaffProfileId == model.StaffProfileId && record.AttendanceDate == model.AttendanceDate))
            ModelState.AddModelError(string.Empty, "Un autre pointage existe déjà pour cette personne à cette date.");
        var role = (await users.GetRolesAsync(record.StaffProfile.User)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
        model.StaffName = $"{record.StaffProfile.FirstName} {record.StaffProfile.LastName}";
        model.StaffRole = role;
        if (!ModelState.IsValid) return View(model);

        record.AttendanceDate = model.AttendanceDate;
        record.CheckIn = model.Status is AttendanceStatus.Absent or AttendanceStatus.Leave ? null : model.CheckIn;
        record.CheckOut = model.Status is AttendanceStatus.Absent or AttendanceStatus.Leave ? null : model.CheckOut;
        record.Status = model.Status;
        record.Note = model.Note?.Trim();
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.GetBaseException() is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError(string.Empty, "Un pointage existe déjà pour cette personne et cette date.");
            return View(model);
        }
        TempData["Success"] = "Le pointage a été mis à jour.";
        return RedirectToAction(nameof(Index), new { date = model.AttendanceDate });
    }

    private async Task PopulateStaffAsync(int? selectedId = null)
    {
        var profiles = await db.StaffProfiles.Include(profile => profile.User).Where(profile => profile.IsActive
                && profile.User != null && (!profile.User.LockoutEnd.HasValue || profile.User.LockoutEnd <= DateTimeOffset.UtcNow))
            .OrderBy(profile => profile.LastName).ThenBy(profile => profile.FirstName).ToListAsync();
        var items = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
        foreach (var profile in profiles)
        {
            if (profile.User is null) continue;
            var role = (await users.GetRolesAsync(profile.User)).FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel";
            items.Add(new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = profile.Id.ToString(),
                Text = $"{profile.FirstName} {profile.LastName} — {role}",
                Selected = profile.Id == selectedId
            });
        }
        ViewBag.Staff = items;
        ViewBag.AttendanceStatuses = Enum.GetValues<AttendanceStatus>();
    }

    private void ValidateAttendance(AttendanceRegisterViewModel model)
    {
        if (model.AttendanceDate > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.AttendanceDate), "Le pointage ne peut pas être enregistré pour une date future.");
        if (!Enum.IsDefined(model.Status))
            ModelState.AddModelError(nameof(model.Status), "Sélectionnez un statut valide.");
        if (model.Status is AttendanceStatus.Present or AttendanceStatus.Late && model.CheckIn is null)
            ModelState.AddModelError(nameof(model.CheckIn), "L’heure d’arrivée est requise pour une présence.");
        if (model.CheckIn.HasValue && model.CheckOut.HasValue && model.CheckOut < model.CheckIn)
            ModelState.AddModelError(nameof(model.CheckOut), "L’heure de sortie doit être postérieure à l’arrivée.");
    }

    public static string AttendanceStatusLabel(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Present => "Présent",
        AttendanceStatus.Late => "En retard",
        AttendanceStatus.Absent => "Absent",
        AttendanceStatus.Leave => "Congé",
        _ => "Inconnu"
    };
}
