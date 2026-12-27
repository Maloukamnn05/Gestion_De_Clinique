using System.Reflection;
using System.Security.Claims;
using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize]
public sealed class StatisticsController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var rows = new List<StatisticRow>();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var direction = User.IsInRole(ClinicRoles.GeneralDirector);
        if (direction || ClinicRoles.HrRoles.Split(',').Any(User.IsInRole))
        {
            rows.Add(new("Comptes utilisateurs", await db.UserRoles.GroupBy(r => r.UserId).Where(g => g.Count() == 1).CountAsync()));
            rows.Add(new("Personnel actif", await db.StaffProfiles.CountAsync(p => p.IsActive)));
            rows.Add(new("Pôles", ClinicPoles.All.Length));
        }
        if (direction || User.IsInRole(ClinicRoles.Secretary))
            rows.Add(new("Rendez-vous", await db.Appointments.CountAsync()));
        if (direction)
        {
            rows.Add(new("Patients", await db.Patients.CountAsync()));
            rows.Add(new("Médecins actifs", await db.Doctors.CountAsync(d => d.IsActive)));
            rows.Add(new("Consultations", await db.Consultations.CountAsync()));
        }
        foreach (var module in OperationCatalog.All.Where(x => direction || x.CanRead(User)))
        {
            var method = typeof(StatisticsController).GetMethod(nameof(Count), BindingFlags.Instance | BindingFlags.NonPublic)!;
            var count = await (Task<int>)method.MakeGenericMethod(module.EntityType).Invoke(this, [module, direction])!;
            rows.Add(new(module.Title, count));
        }
        rows.Add(new("Mes notifications non lues", await db.Set<ClinicNotification>().CountAsync(x => x.UserId == userId && x.ReadAtUtc == null)));
        return View(rows);
    }

    private async Task<int> Count<T>(OperationDefinition module, bool direction) where T : class, IOperationRecord
    {
        IQueryable<T> query = db.Set<T>();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!direction && module.HasPatient && ClinicRoles.IsDoctor(User))
        {
            var doctorId = await db.StaffProfiles.Where(x => x.UserId == userId && x.IsActive).Select(x => x.DoctorId).FirstOrDefaultAsync();
            if (doctorId is null) return 0;
            query = query.Where(x => db.Appointments.Any(a => a.PatientId == EF.Property<int>(x,"PatientId") && a.DoctorId == doctorId));
            if (module.Key is "prescriptions" or "bloc-operatoire") query = query.Where(x => EF.Property<int>(x, "DoctorId") == doctorId);
        }
        if (!direction && module.Key == "plannings" && !ClinicRoles.HrRoles.Split(',').Any(User.IsInRole))
            query = query.Where(x => db.StaffProfiles.Any(s => s.UserId == userId && s.Id == EF.Property<int>(x,"StaffProfileId")));
        return await query.CountAsync();
    }
}
public sealed record StatisticRow(string Label, int Count);
