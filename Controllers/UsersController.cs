using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Administrator)]
public sealed class UsersController(UserManager<ClinicUser> users, RoleManager<IdentityRole> roles, ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["AccountMode"] = "all";
        return View(await BuildAccountListAsync(users.Users.OrderBy(user => user.DisplayName)));
    }

    public async Task<IActionResult> PendingAccess()
    {
        ViewData["Title"] = "Premiers accès";
        return View(await BuildAccountListAsync(users.Users.Where(user => user.MustChangePassword).OrderBy(user => user.DisplayName)));
    }

    public async Task<IActionResult> Suspended()
    {
        var now = DateTimeOffset.UtcNow;
        ViewData["Title"] = "Comptes désactivés";
        return View(await BuildAccountListAsync(users.Users.Where(user => user.LockoutEnd.HasValue && user.LockoutEnd > now).OrderBy(user => user.DisplayName)));
    }

    private async Task<IReadOnlyList<UserListItem>> BuildAccountListAsync(IQueryable<ClinicUser> query)
    {
        var accounts = await query.ToListAsync();
        var model = new List<UserListItem>();
        foreach (var user in accounts)
        {
            model.Add(new UserListItem
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email ?? string.Empty,
                IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow,
                MustChangePassword = user.MustChangePassword,
                Roles = await users.GetRolesAsync(user)
            });
        }
        return model;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = await roles.Roles.Where(r => r.Name != ClinicRoles.Patient).Select(r => r.Name!).OrderBy(n => n).ToListAsync();
        ViewBag.ContractTypes = ClinicContractTypes.All;
        return View(new UserCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
        var availableRoles = await roles.Roles.Where(r => r.Name != ClinicRoles.Patient).Select(r => r.Name!).ToListAsync();
        ViewBag.Roles = availableRoles;
        ViewBag.ContractTypes = ClinicContractTypes.All;
        if (!availableRoles.Contains(model.Role) || !ClinicPoles.All.Any(p => p.Code == model.Pole && p.Roles.Contains(model.Role)))
            ModelState.AddModelError(nameof(model.Role), "Sélectionnez un rôle valide.");
        if (model.Role == ClinicRoles.Patient)
            ModelState.AddModelError(nameof(model.Role), "Créez un accès patient depuis le portail patient de la version locale.");
        if (ClinicRoles.StaffRoles.Contains(model.Role))
        {
            if (model.JoinedAt > DateOnly.FromDateTime(DateTime.Today))
                ModelState.AddModelError(nameof(model.JoinedAt), "La date d’entrée ne peut pas être dans le futur.");
            if (!ClinicContractTypes.All.Contains(model.ContractType))
                ModelState.AddModelError(nameof(model.ContractType), "Sélectionnez un type de contrat valide.");
            if (ClinicRoles.Doctors.Contains(model.Role) && string.IsNullOrWhiteSpace(model.Specialty))
                ModelState.AddModelError(nameof(model.Specialty), "La spécialité est obligatoire pour un médecin.");
        }
        if (!ModelState.IsValid)
            return View(model);

        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ClinicUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true,
            DisplayName = $"{model.FirstName.Trim()} {model.LastName.Trim()}",
            LockoutEnabled = true,
            MustChangePassword = true
        };
        var result = await users.CreateAsync(user, model.TemporaryPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var roleResult = await users.AddToRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        if (ClinicRoles.StaffRoles.Contains(model.Role))
        {
            int? doctorId = null;
            if (ClinicRoles.Doctors.Contains(model.Role))
            {
                var doctor = new Doctor
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    Specialty = model.Specialty!.Trim(),
                    Email = model.Email,
                    IsActive = true
                };
                db.Doctors.Add(doctor);
                await db.SaveChangesAsync();
                doctorId = doctor.Id;
            }

            db.StaffProfiles.Add(new StaffProfile
            {
                UserId = user.Id,
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                JoinedAt = model.JoinedAt,
                ContractType = model.ContractType,
                Specialty = ClinicRoles.Doctors.Contains(model.Role) ? model.Specialty!.Trim() : null,
                DoctorId = doctorId
            });
            await db.SaveChangesAsync();
        }

        NotificationsService.Add(db, user.Id, "Bienvenue", "Votre compte a été créé. Consultez votre profil et vos notifications.");
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = ClinicRoles.StaffRoles.Contains(model.Role)
            ? $"Le compte et la fiche de {user.DisplayName} ont été créés. Un changement de mot de passe sera exigé à sa première connexion."
            : $"Le compte de {user.DisplayName} a été créé avec le rôle {model.Role}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null)
            return NotFound();
        if (user.Id == users.GetUserId(User))
        {
            TempData["Error"] = "Vous ne pouvez pas désactiver votre propre compte.";
            return RedirectToAction(nameof(Index));
        }

        var isLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
        user.LockoutEnabled = true;
        await users.SetLockoutEndDateAsync(user, isLocked ? null : DateTimeOffset.MaxValue);
        TempData["Success"] = isLocked ? "Le compte a été réactivé." : "Le compte a été désactivé.";
        return RedirectToAction(nameof(Index));
    }
}

public sealed class UserListItem
{
    public string Id { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsLocked { get; init; }
    public bool MustChangePassword { get; init; }
    public IList<string> Roles { get; init; } = [];
}
