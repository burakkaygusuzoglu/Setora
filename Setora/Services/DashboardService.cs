using Microsoft.EntityFrameworkCore;
using Setora.Data;
using Setora.Models;

namespace Setora.Services;

public class DayCount
{
    public DateTime Day { get; set; }
    public int Count { get; set; }
}

public class PlanCount
{
    public string PlanName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DashboardStats
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ExpiredMembers { get; set; }
    public int TodayCheckIns { get; set; }
    public List<Member> ExpiringSoon { get; set; } = new();
    public List<DayCount> CheckInsLast7Days { get; set; } = new();
    public List<PlanCount> MembersByPlan { get; set; } = new();
}

// Calculates the statistics shown on the dashboard
public class DashboardService
{
    public async Task<DashboardStats> GetStatsAsync()
    {
        using var db = new AppDbContext();
        DateTime today = DateTime.Today;

        var members = await db.Members.AsNoTracking().Include(m => m.Plan).ToListAsync();
        var plans = await db.Plans.AsNoTracking().OrderBy(p => p.DurationInMonths).ToListAsync();

        DateTime weekStart = today.AddDays(-6);
        var recentTimes = await db.CheckIns.AsNoTracking()
                                           .Where(c => c.CheckInTime >= weekStart)
                                           .Select(c => c.CheckInTime)
                                           .ToListAsync();

        var days = Enumerable.Range(0, 7)
            .Select(i => weekStart.AddDays(i))
            .Select(day => new DayCount { Day = day, Count = recentTimes.Count(t => t.Date == day) })
            .ToList();

        return new DashboardStats
        {
            TotalMembers = members.Count,
            ActiveMembers = members.Count(m => m.IsActive && !m.IsExpired),
            ExpiredMembers = members.Count(m => m.IsExpired),
            TodayCheckIns = days.Last().Count,
            CheckInsLast7Days = days,
            ExpiringSoon = members.Where(m => !m.IsExpired && m.MembershipEndDate.Date <= today.AddDays(7))
                                  .OrderBy(m => m.MembershipEndDate)
                                  .ToList(),
            MembersByPlan = plans.Select(p => new PlanCount
            {
                PlanName = p.Name,
                Count = members.Count(m => m.PlanId == p.Id)
            }).ToList()
        };
    }
}
