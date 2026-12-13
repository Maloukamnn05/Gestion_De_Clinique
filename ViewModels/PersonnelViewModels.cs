using System.ComponentModel.DataAnnotations;
using Gestion_De_Clinique.Models;

namespace Gestion_De_Clinique.ViewModels;

public sealed class PersonnelListItem
{
    public int Id { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string? Specialty { get; init; }
    public DateOnly JoinedAt { get; init; }
    public string ContractType { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class StaffProfileEditViewModel
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly JoinedAt { get; set; }

    [Required]
    public string ContractType { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Specialty { get; set; }

    public bool IsActive { get; set; }
}

public sealed class AttendanceRegisterViewModel
{
    public int? Id { get; set; }

    [Required]
    public int StaffProfileId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly AttendanceDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [DataType(DataType.Time)]
    public TimeOnly? CheckIn { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? CheckOut { get; set; }

    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [StringLength(400)]
    public string? Note { get; set; }

    public string StaffName { get; set; } = string.Empty;
    public string StaffRole { get; set; } = string.Empty;
}

public sealed class AttendanceListItem
{
    public int StaffProfileId { get; init; }
    public int? RecordId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? CheckIn { get; init; }
    public string? CheckOut { get; init; }
    public string? Note { get; init; }
}
