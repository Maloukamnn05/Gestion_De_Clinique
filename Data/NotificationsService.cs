using Gestion_De_Clinique.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Data;

public static class NotificationsService
{
    public static void Configure(ModelBuilder builder)
    {
        builder.Entity<ClinicNotification>(e =>
        {
            e.ToTable("ClinicNotifications");
            e.HasIndex(x => new { x.UserId, x.ReadAtUtc, x.CreatedAtUtc });
            e.HasOne<ClinicUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    public static void Add(ClinicDbContext db, string userId, string title, string message, string? module = null)
    {
        db.Set<ClinicNotification>().Add(new ClinicNotification
        {
            UserId = userId, Title = title, Message = message, ModuleKey = module, CreatedAtUtc = DateTime.UtcNow
        });
    }

    // Called in the same SaveChanges as the appointment write; no patient identity in the alert.
    public static async Task AppointmentChanged(ClinicDbContext db, int doctorId, string message)
    {
        var ids = await db.StaffProfiles.Where(s => s.DoctorId == doctorId && s.IsActive).Select(s => s.UserId).ToListAsync();
        foreach (var id in ids) Add(db, id, "Rendez-vous", message, "appointments");
    }
}
