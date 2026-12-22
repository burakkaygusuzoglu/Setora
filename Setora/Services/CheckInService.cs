using Microsoft.EntityFrameworkCore;
using Setora.Data;
using Setora.Models;

namespace Setora.Services;

public class CheckInService
{
    // All check-ins of one day, newest first, with member and plan (JOIN)
    public async Task<List<CheckIn>> GetByDateAsync(DateTime date)
    {
        using var db = new AppDbContext();
        DateTime start = date.Date;
        DateTime end = start.AddDays(1);
        return await db.CheckIns.AsNoTracking()
                                .Include(c => c.Member).ThenInclude(m => m!.Plan)
                                .Where(c => c.CheckInTime >= start && c.CheckInTime < end)
                                .OrderByDescending(c => c.CheckInTime)
                                .ToListAsync();
    }

    public async Task<bool> HasCheckedInTodayAsync(int memberId)
    {
        using var db = new AppDbContext();
        DateTime today = DateTime.Today;
        return await db.CheckIns.AnyAsync(c => c.MemberId == memberId && c.CheckInTime >= today);
    }

    public async Task AddAsync(int memberId)
    {
        using var db = new AppDbContext();
        db.CheckIns.Add(new CheckIn { MemberId = memberId, CheckInTime = DateTime.Now });
        await db.SaveChangesAsync();
    }
}
