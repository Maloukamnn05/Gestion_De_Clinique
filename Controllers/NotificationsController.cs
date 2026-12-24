using System.Security.Claims;
using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize]
public sealed class NotificationsController(ClinicDbContext db) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private IQueryable<ClinicNotification> Mine => db.Set<ClinicNotification>().Where(x => x.UserId == UserId);

    [HttpGet]
    public async Task<IActionResult> Index(bool unread = false, int page = 1)
    {
        page = Math.Clamp(page, 1, 10000);
        var query = unread ? Mine.Where(x => x.ReadAtUtc == null) : Mine;
        ViewData["Unread"] = unread;
        ViewData["Page"] = page;
        ViewData["UnreadCount"] = await Mine.CountAsync(x => x.ReadAtUtc == null);
        var items = await query.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id).Skip((page - 1) * 50).Take(51).ToListAsync();
        ViewData["HasNext"] = items.Count > 50;
        return View(items.Take(50).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Read(long id)
    {
        var item = await Mine.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        if (item.ReadAtUtc is null) { item.ReadAtUtc = DateTime.UtcNow; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReadAll()
    {
        await Mine.Where(x => x.ReadAtUtc == null).ExecuteUpdateAsync(s => s.SetProperty(x => x.ReadAtUtc, DateTime.UtcNow));
        return RedirectToAction(nameof(Index));
    }
}
