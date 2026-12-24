using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize]
public sealed class ProfileController(UserManager<ClinicUser> users, SignInManager<ClinicUser> signIn, ClinicDbContext db) : Controller
{
    private async Task<ProfileViewModel> Build(ClinicUser user) => new()
    {
        DisplayName = user.DisplayName, Email = user.Email ?? "", PhoneNumber = user.PhoneNumber,
        Roles = (await users.GetRolesAsync(user)).ToArray(),
        Poles = ClinicPoles.ForUser(User).Select(p => p.Name).ToArray(),
        Staff = await db.StaffProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == user.Id)
    };

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Challenge() : View(await Build(user));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePhone([Bind("PhoneNumber")] ProfileViewModel form)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        if (ModelState.IsValid)
        {
            var result = await users.SetPhoneNumberAsync(user, form.PhoneNumber);
            if (result.Succeeded)
            {
                await signIn.RefreshSignInAsync(user);
                TempData["Success"] = "Vos coordonnées ont été mises à jour.";
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        }
        var model = await Build(user);
        model.PhoneNumber = form.PhoneNumber;
        return View("Index", model);
    }
}
