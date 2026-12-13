using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.ViewComponents;

public sealed class NotificationsViewComponent(ClinicDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = HttpContext.User;
        if (user.IsInRole(ClinicRoles.Administrator))
        {
            var pendingAccounts = await db.Users.CountAsync(account => account.MustChangePassword);
            return View(new NotificationSummary(
                pendingAccounts,
                "Comptes à activer",
                pendingAccounts == 0
                    ? "Aucun compte en attente de changement de mot de passe."
                    : $"{pendingAccounts} compte(s) doivent encore définir leur mot de passe personnel.",
                "Users", "Index"));
        }

        var now = DateTime.Now;
        var upcoming = await db.Appointments.CountAsync(appointment =>
            appointment.StartsAt >= now && appointment.StartsAt <= now.AddHours(24)
            && (appointment.Status == AppointmentStatus.Planned || appointment.Status == AppointmentStatus.Confirmed));
        return View(new NotificationSummary(
            upcoming,
            "Prochains rendez-vous",
            upcoming == 0
                ? "Aucun rendez-vous prévu dans les prochaines 24 heures."
                : $"{upcoming} rendez-vous prévu(s) dans les prochaines 24 heures.",
            "Appointments", "Index"));
    }
}

public sealed record NotificationSummary(int Count, string Title, string Message, string Controller, string Action);
