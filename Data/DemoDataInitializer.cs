using Gestion_De_Clinique.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Data;

/// <summary>Seeds fictitious patients for an empty local/demo clinic database.</summary>
public static class DemoDataInitializer
{
    public static async Task SeedPatientsIfEmptyAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        if (await db.Patients.AnyAsync())
            return;

        var today = DateTime.UtcNow.Date;
        db.Patients.AddRange(
            new Patient { FirstName = "Amine", LastName = "El Idrissi", BirthDate = new DateTime(1988, 4, 12), Phone = "0600000001", Email = "amine.elidrissi@example.test", Address = "Casablanca", CreatedAtUtc = today.AddDays(-1) },
            new Patient { FirstName = "Salma", LastName = "Bennani", BirthDate = new DateTime(1995, 9, 3), Phone = "0600000002", Email = "salma.bennani@example.test", Address = "Rabat", CreatedAtUtc = today.AddDays(-2) },
            new Patient { FirstName = "Youssef", LastName = "Alaoui", BirthDate = new DateTime(1979, 1, 25), Phone = "0600000003", Email = "youssef.alaoui@example.test", Address = "Mohammedia", CreatedAtUtc = today.AddDays(-3) },
            new Patient { FirstName = "Nour", LastName = "Tazi", BirthDate = new DateTime(2001, 6, 17), Phone = "0600000004", Email = "nour.tazi@example.test", Address = "Casablanca", CreatedAtUtc = today.AddDays(-4) },
            new Patient { FirstName = "Imane", LastName = "Berrada", BirthDate = new DateTime(1983, 11, 8), Phone = "0600000005", Email = "imane.berrada@example.test", Address = "El Jadida", CreatedAtUtc = today.AddDays(-5) },
            new Patient { FirstName = "Omar", LastName = "Fassi", BirthDate = new DateTime(1968, 2, 19), Phone = "0600000006", Email = "omar.fassi@example.test", Address = "Casablanca", CreatedAtUtc = today.AddDays(-6) },
            new Patient { FirstName = "Aya", LastName = "Mansouri", BirthDate = new DateTime(1999, 7, 30), Phone = "0600000007", Email = "aya.mansouri@example.test", Address = "Rabat", CreatedAtUtc = today.AddDays(-7) },
            new Patient { FirstName = "Hamza", LastName = "Chraibi", BirthDate = new DateTime(1990, 12, 5), Phone = "0600000008", Email = "hamza.chraibi@example.test", Address = "Settat", CreatedAtUtc = today.AddDays(-8) }
        );
        await db.SaveChangesAsync();
    }
}
