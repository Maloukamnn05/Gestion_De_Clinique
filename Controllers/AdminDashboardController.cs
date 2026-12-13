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
        var roles = await db.Roles.AsNoTracking().OrderBy(role => role.Name).ToListAsync();
        var roleCounts = new List<RoleAccountCount>();
        foreach (var role in roles)
        {
            var count = await db.UserRoles.CountAsync(userRole => userRole.RoleId == role.Id);
            roleCounts.Add(new RoleAccountCount(role.Name ?? "Rôle", count));
        }

        var now = DateTimeOffset.UtcNow;
        var model = new AdminDashboardViewModel
        {
            AccountCount = await db.Users.CountAsync(),
            PendingFirstLoginCount = await db.Users.CountAsync(user => user.MustChangePassword),
            DisabledAccountCount = await db.Users.CountAsync(user => user.LockoutEnd.HasValue && user.LockoutEnd > now),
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
