using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Data;

public static class IdentityInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        await db.Database.CanConnectAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var storedRoles = await roleManager.Roles.Select(r => r.Name).ToListAsync();
        if (storedRoles.Any(r => r is null || !ClinicRoles.All.Contains(r)))
            throw new InvalidOperationException("Ancien catalogue de rôles détecté. Exécutez Database/ApplyLocalMigration.ps1 après sauvegarde.");
        foreach (var role in ClinicRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Impossible de créer le rôle {role}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ClinicUser>>();
        var bootstrap = new (string Section, string Role, bool Staff)[]
        {
            ("AdminBootstrap", ClinicRoles.Administrator, false),
            ("DirectorBootstrap", ClinicRoles.GeneralDirector, true),
            ("SecretaryBootstrap", ClinicRoles.Secretary, true),
            ("NurseBootstrap", ClinicRoles.Nurse, true),
            ("DoctorBootstrap", ClinicRoles.Doctor, true),
            ("AccountantBootstrap", ClinicRoles.Accountant, true)
        };
        foreach (var (section, role, staff) in bootstrap)
            await EnsureBootstrapUserAsync(userManager, db, configuration, section, role, staff);
    }

    private static async Task EnsureBootstrapUserAsync(
        UserManager<ClinicUser> userManager, ClinicDbContext db, IConfiguration configuration,
        string section, string role, bool staff)
    {
        var email = configuration[$"{section}:Email"];
        var password = configuration[$"{section}:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var firstName = configuration[$"{section}:FirstName"] ?? "Compte";
        var lastName = configuration[$"{section}:LastName"] ?? "Démonstration";
        var displayName = configuration[$"{section}:DisplayName"] ?? $"{firstName} {lastName}";
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = await userManager.FindByEmailAsync(email);
        var isNew = user is null;
        if (user is not null && (!ClinicRoles.HasSingleRole(await userManager.GetRolesAsync(user)) || !await userManager.IsInRoleAsync(user, role)))
            throw new InvalidOperationException($"Le compte {email} existe avec un autre profil ou est archivé. Utilisez un compte autorisé distinct.");
        if (user is null)
        {
            user = new ClinicUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayName,
                LockoutEnabled = true,
                MustChangePassword = true
            };
            var create = await userManager.CreateAsync(user, password);
            if (!create.Succeeded)
                throw new InvalidOperationException($"Impossible de créer le compte {role}: " + string.Join(", ", create.Errors.Select(e => e.Description)));
        }

        if (isNew)
        {
            var assign = await userManager.AddToRoleAsync(user, role);
            if (!assign.Succeeded)
                throw new InvalidOperationException($"Impossible d’attribuer le rôle {role}: " + string.Join(", ", assign.Errors.Select(e => e.Description)));
        }

        if (!staff || await db.StaffProfiles.AnyAsync(profile => profile.UserId == user.Id))
        {
            await transaction.CommitAsync();
            return;
        }

        if (user.DisplayName != displayName)
        {
            user.DisplayName = displayName;
            var update = await userManager.UpdateAsync(user);
            if (!update.Succeeded)
                throw new InvalidOperationException("Impossible de mettre à jour le nom du personnel: " + string.Join(", ", update.Errors.Select(e => e.Description)));
        }

        var joinedAtValue = configuration[$"{section}:JoinedAt"];
        if (!DateOnly.TryParse(joinedAtValue, out var joinedAt))
            throw new InvalidOperationException($"La date d’entrée de {email} doit être fournie au format AAAA-MM-JJ dans les User Secrets.");

        var contractType = configuration[$"{section}:ContractType"];
        if (!ClinicContractTypes.All.Contains(contractType))
            throw new InvalidOperationException($"Le type de contrat de {email} est invalide.");

        int? doctorId = null;
        var specialty = configuration[$"{section}:Specialty"];
        if (ClinicRoles.Doctors.Contains(role))
        {
            if (string.IsNullOrWhiteSpace(specialty))
                throw new InvalidOperationException($"La spécialité de {email} doit être définie dans les User Secrets.");
            var doctor = new Doctor
            {
                FirstName = firstName,
                LastName = lastName,
                Specialty = specialty,
                Email = email,
                IsActive = true
            };
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();
            doctorId = doctor.Id;
        }

        db.StaffProfiles.Add(new StaffProfile
        {
            UserId = user.Id,
            FirstName = firstName,
            LastName = lastName,
            JoinedAt = joinedAt,
            ContractType = contractType!,
            Specialty = ClinicRoles.Doctors.Contains(role) ? specialty : null,
            DoctorId = doctorId,
            IsActive = true
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
