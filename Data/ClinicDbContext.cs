using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Data;

public sealed class ClinicDbContext(DbContextOptions<ClinicDbContext> options)
    : IdentityDbContext<ClinicUser, IdentityRole, string>(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        OperationsMapping.Configure(builder);
        NotificationsService.Configure(builder);
        builder.Entity<ClinicPoleRecord>().ToTable("ClinicPoles").HasKey(x => x.Code);

        builder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patients");
            entity.HasIndex(p => new { p.LastName, p.FirstName });
            entity.Property(p => p.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(p => p.AdministrativeNotes).HasMaxLength(1000);
            entity.HasMany(p => p.Appointments).WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Doctor>(entity =>
        {
            entity.ToTable("Doctors");
            entity.HasIndex(d => new { d.LastName, d.FirstName });
            entity.HasMany(d => d.Appointments).WithOne(a => a.Doctor)
                .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Appointment>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasIndex(a => new { a.PatientId, a.StartsAt });
            entity.Property(a => a.StartsAt).HasColumnType("datetime2");
            entity.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(a => a.Consultation).WithOne(c => c.Appointment)
                .HasForeignKey<Consultation>(c => c.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Consultation>(entity =>
        {
            entity.ToTable("Consultations");
            entity.HasIndex(c => c.AppointmentId).IsUnique();
            entity.Property(c => c.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        });

        builder.Entity<ClinicUser>(entity =>
        {
            entity.Property(u => u.DisplayName).HasMaxLength(160).HasDefaultValue(string.Empty);
            entity.Property(u => u.MustChangePassword).HasDefaultValue(false);
        });

        builder.Entity<StaffProfile>(entity =>
        {
            entity.ToTable("StaffProfiles");
            entity.HasIndex(profile => profile.UserId).IsUnique();
            entity.HasIndex(profile => profile.DoctorId).IsUnique().HasFilter("[DoctorId] IS NOT NULL");
            entity.Property(profile => profile.JoinedAt).HasColumnType("date");
            entity.Property(profile => profile.ContractType).HasMaxLength(30);
            entity.Property(profile => profile.Specialty).HasMaxLength(120);
            entity.HasOne(profile => profile.User).WithOne()
                .HasForeignKey<StaffProfile>(profile => profile.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(profile => profile.Doctor).WithOne()
                .HasForeignKey<StaffProfile>(profile => profile.DoctorId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AttendanceRecord>(entity =>
        {
            entity.ToTable("AttendanceRecords");
            entity.HasIndex(record => new { record.StaffProfileId, record.AttendanceDate }).IsUnique();
            entity.Property(record => record.AttendanceDate).HasColumnType("date");
            entity.Property(record => record.CheckIn).HasColumnType("time");
            entity.Property(record => record.CheckOut).HasColumnType("time");
            entity.Property(record => record.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(record => record.StaffProfile).WithMany(profile => profile.AttendanceRecords)
                .HasForeignKey(record => record.StaffProfileId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
