using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_De_Clinique.Controllers;

public sealed class AccountController(SignInManager<ClinicUser> signInManager) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        ViewData["LoginStep"] = ClinicPoles.IsValidSelection(model.SelectedPole, model.SelectedRole);
        if (!(ViewData["LoginStep"] is true))
            ModelState.AddModelError(nameof(model.SelectedRole), "Sélectionnez un profil valide.");
        if (!ModelState.IsValid)
            return View(model);

        var user = await signInManager.UserManager.FindByEmailAsync(model.Email);
        var roles = user is null ? Array.Empty<string>() : (await signInManager.UserManager.GetRolesAsync(user)).ToArray();
        if (user is null || !ClinicRoles.HasSingleRole(roles) || !roles.Contains(model.SelectedRole))
        {
            ModelState.AddModelError(string.Empty, "Adresse e-mail, mot de passe ou profil incorrect.");
            return View(model);
        }
        var result = await signInManager.PasswordSignInAsync(
            user, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            if (user.MustChangePassword)
                return RedirectToAction(nameof(ChangePassword));
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Le compte est temporairement verrouillé. Réessayez plus tard."
            : "Adresse e-mail, mot de passe ou profil incorrect.");
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await signInManager.UserManager.GetUserAsync(User);
        if (user is null)
            return RedirectToAction(nameof(Login));

        var result = await signInManager.UserManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        user.MustChangePassword = false;
        var update = await signInManager.UserManager.UpdateAsync(user);
        if (!update.Succeeded)
        {
            foreach (var error in update.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Votre mot de passe a été modifié.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
