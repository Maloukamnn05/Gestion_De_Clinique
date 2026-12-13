namespace Gestion_De_Clinique.ViewModels;

public sealed class AdminDashboardViewModel
{
    public int AccountCount { get; init; }
    public int PendingFirstLoginCount { get; init; }
    public int DisabledAccountCount { get; init; }
    public int StaffCount { get; init; }
    public int TodayAttendanceCount { get; init; }
    public int TodayAttendancePendingCount { get; init; }
    public IReadOnlyList<RoleAccountCount> RoleCounts { get; init; } = [];
}

public sealed record RoleAccountCount(string Role, int Count);
