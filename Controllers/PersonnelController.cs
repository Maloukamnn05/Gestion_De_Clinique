using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.HrRoles)]
public sealed class PersonnelController(ClinicDbContext db, UserManager<ClinicUser> users) : Controller
{
    public async Task<IActionResult> Index(string? search, string? role)
    {
        var profiles = await db.StaffProfiles.AsNoTracking()
            .Include(profile => profile.User)
            .Where(profile => profile.User != null)
            .OrderBy(profile => profile.LastName).ThenBy(profile => profile.FirstName)
            .ToListAsync();

        var model = new List<PersonnelListItem>();
        foreach (var profile in profiles)
        {
            var profileRoles = await users.GetRolesAsync(profile.User!);
            if (!ClinicRoles.HasSingleRole(profileRoles) || !profileRoles.Any(ClinicRoles.StaffRoles.Contains)) continue;
            var staffRole = profileRoles.Single();
            var fullName = $"{profile.FirstName} {profile.LastName}";
            if (!string.IsNullOrWhiteSpace(search)
                && !fullName.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                && !(profile.User!.Email?.Contains(search, StringComparison.CurrentCultureIgnoreCase) ?? false))
                continue;
            if (!string.IsNullOrWhiteSpace(role) && staffRole != role)
                continue;

            model.Add(new PersonnelListItem
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Email = profile.User!.Email ?? string.Empty,
                Role = staffRole,
                Specialty = profile.Specialty,
                JoinedAt = profile.JoinedAt,
                ContractType = profile.ContractType,
                IsActive = profile.IsActive && !(profile.User.LockoutEnd > DateTimeOffset.UtcNow)
            });
        }

        ViewData["Search"] = search;
        ViewData["SelectedRole"] = role;
        ViewBag.StaffRoles = ClinicRoles.StaffRoles;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var profile = await db.StaffProfiles.Include(item => item.User).FirstOrDefaultAsync(item => item.Id == id);
        if (profile?.User is null) return NotFound();
        var roles = await users.GetRolesAsync(profile.User);
        if (!ClinicRoles.HasSingleRole(roles) || !roles.Any(ClinicRoles.StaffRoles.Contains)) return NotFound();
        var model = new StaffProfileEditViewModel
        {
            Id = profile.Id,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Email = profile.User.Email ?? string.Empty,
            Role = roles.FirstOrDefault(ClinicRoles.StaffRoles.Contains) ?? "Personnel",
            JoinedAt = profile.JoinedAt,
            ContractType = profile.ContractType,
            Specialty = profile.Specialty,
            IsActive = profile.IsActive && !(profile.User.LockoutEnd > DateTimeOffset.UtcNow)
        };
        ViewBag.ContractTypes = ClinicContractTypes.All;
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StaffProfileEditViewModel model)
    {
        if (id != model.Id) return BadRequest();
        ViewBag.ContractTypes = ClinicContractTypes.All;
        if (!ClinicRoles.StaffRoles.Contains(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Le rôle du membre du personnel n’est pas valide.");
        if (model.JoinedAt > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.JoinedAt), "La date d’entrée ne peut pas être dans le futur.");
        if (!ClinicContractTypes.All.Contains(model.ContractType))
            ModelState.AddModelError(nameof(model.ContractType), "Sélectionnez un type de contrat valide.");
        if (ClinicRoles.Doctors.Contains(model.Role) && string.IsNullOrWhiteSpace(model.Specialty))
            ModelState.AddModelError(nameof(model.Specialty), "La spécialité est obligatoire pour un médecin.");
        if (!ModelState.IsValid)
            return View(model);

        var profile = await db.StaffProfiles.Include(item => item.User).Include(item => item.Doctor)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (profile?.User is null) return NotFound();
        var existingRoles = await users.GetRolesAsync(profile.User);
        if (!existingRoles.Contains(model.Role))
            return BadRequest("Le changement de fonction doit être réalisé depuis la gestion sécurisée des rôles.");

        profile.FirstName = model.FirstName.Trim();
        profile.LastName = model.LastName.Trim();
        profile.JoinedAt = model.JoinedAt;
        profile.ContractType = model.ContractType;
        profile.Specialty = ClinicRoles.Doctors.Contains(model.Role) ? model.Specialty!.Trim() : null;
        profile.IsActive = model.IsActive;
        profile.User.DisplayName = $"{profile.FirstName} {profile.LastName}";
        profile.User.LockoutEnabled = true;
        if (ClinicRoles.Doctors.Contains(model.Role))
        {
            if (profile.Doctor is null)
            {
                profile.Doctor = new Doctor { IsActive = model.IsActive };
            }
            profile.Doctor.FirstName = profile.FirstName;
            profile.Doctor.LastName = profile.LastName;
            profile.Doctor.Specialty = profile.Specialty!;
            profile.Doctor.Email = profile.User.Email;
            profile.Doctor.IsActive = model.IsActive;
        }

        var userUpdate = await users.UpdateAsync(profile.User);
        if (!userUpdate.Succeeded)
        {
            foreach (var error in userUpdate.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }
        await users.SetLockoutEndDateAsync(profile.User, model.IsActive ? null : DateTimeOffset.MaxValue);
        await db.SaveChangesAsync();
        TempData["Success"] = $"La fiche de {profile.FirstName} {profile.LastName} a été mise à jour.";
        return RedirectToAction(nameof(Index));
    }
}
