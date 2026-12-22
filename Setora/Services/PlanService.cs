using Microsoft.EntityFrameworkCore;
using Setora.Data;
using Setora.Models;

namespace Setora.Services;

// All database operations for membership plans (CRUD)
public class PlanService
{
    // READ: all plans, sorted by duration
    public async Task<List<MembershipPlan>> GetAllAsync()
    {
        using var db = new AppDbContext();
        return await db.Plans.AsNoTracking()
                             .OrderBy(p => p.DurationInMonths)
                             .ToListAsync();
    }

    // CREATE
    public async Task AddAsync(MembershipPlan plan)
    {
        using var db = new AppDbContext();
        db.Plans.Add(plan);
        await db.SaveChangesAsync();
    }

    // UPDATE
    public async Task UpdateAsync(MembershipPlan plan)
    {
        using var db = new AppDbContext();
        db.Plans.Update(plan);
        await db.SaveChangesAsync();
    }

    // DELETE: returns false if the plan still has members
    public async Task<bool> DeleteAsync(int id)
    {
        using var db = new AppDbContext();

        bool hasMembers = await db.Members.AnyAsync(m => m.PlanId == id);
        if (hasMembers) return false;

        var plan = await db.Plans.FindAsync(id);
        if (plan is null) return false;

        db.Plans.Remove(plan);
        await db.SaveChangesAsync();
        return true;
    }
}
