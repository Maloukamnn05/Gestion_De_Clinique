using System.Security.Claims;
using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.ViewComponents;

public sealed class NotificationsViewComponent(ClinicDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var id = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var query = db.Set<ClinicNotification>().AsNoTracking().Where(x => x.UserId == id && x.ReadAtUtc == null);
        var count = await query.CountAsync();
        var recent = await query.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id).Take(5).ToListAsync();
        return View(new NotificationSummary(count, recent));
    }
}

public sealed record NotificationSummary(int Count, IReadOnlyList<ClinicNotification> Recent);
