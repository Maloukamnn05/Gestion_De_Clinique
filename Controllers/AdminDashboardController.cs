using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.Administrator)]
public sealed class AdminDashboardController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var roles = await db.Roles.AsNoTracking().Where(role => role.Name != null && ClinicRoles.All.Contains(role.Name)).OrderBy(role => role.Name).ToListAsync();
        var roleCounts = new List<RoleAccountCount>();
        foreach (var role in roles)
        {
            var count = await db.UserRoles.CountAsync(userRole => userRole.RoleId == role.Id);
            roleCounts.Add(new RoleAccountCount(role.Name ?? "Rôle", count));
        }

        var now = DateTimeOffset.UtcNow;
        var activeAccountIds = db.UserRoles.GroupBy(ur => ur.UserId).Where(g => g.Count() == 1).Select(g => g.Key);
        var accounts = db.Users.Where(user => activeAccountIds.Contains(user.Id));
        var model = new AdminDashboardViewModel
        {
            AccountCount = await accounts.CountAsync(),
            PendingFirstLoginCount = await accounts.CountAsync(user => user.MustChangePassword),
            DisabledAccountCount = await accounts.CountAsync(user => user.LockoutEnd.HasValue && user.LockoutEnd > now),
            StaffCount = await db.StaffProfiles.CountAsync(profile => profile.IsActive && profile.User != null
                && (!profile.User.LockoutEnd.HasValue || profile.User.LockoutEnd <= now)),
            TodayAttendanceCount = await db.AttendanceRecords.CountAsync(record => record.AttendanceDate == DateOnly.FromDateTime(DateTime.Today)),
            TodayAttendancePendingCount = await db.StaffProfiles.CountAsync(profile => profile.IsActive && profile.User != null
                && (!profile.User.LockoutEnd.HasValue || profile.User.LockoutEnd <= now)
                && !profile.AttendanceRecords.Any(record => record.AttendanceDate == DateOnly.FromDateTime(DateTime.Today))),
            RoleCounts = roleCounts
        };
        return View(model);
    }
}
