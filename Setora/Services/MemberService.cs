using Microsoft.EntityFrameworkCore;
using Setora.Data;
using Setora.Models;

namespace Setora.Services;

// All database operations for members (CRUD)
public class MemberService
{
    // READ: all members together with their plan (Include = SQL JOIN)
    public async Task<List<Member>> GetAllAsync()
    {
        using var db = new AppDbContext();
        return await db.Members.AsNoTracking()
                               .Include(m => m.Plan)
                               .ToListAsync();
    }

    // READ: one member by id
    public async Task<Member?> GetByIdAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Members.AsNoTracking()
                               .Include(m => m.Plan)
                               .FirstOrDefaultAsync(m => m.Id == id);
    }

    // CREATE
    public async Task AddAsync(Member member)
    {
        using var db = new AppDbContext();
        member.Plan = null;            // only PlanId is saved, not the plan object
        db.Members.Add(member);
        await db.SaveChangesAsync();
    }

    // UPDATE
    public async Task UpdateAsync(Member member)
    {
        using var db = new AppDbContext();
        member.Plan = null;
        db.Members.Update(member);
        await db.SaveChangesAsync();
    }

    // DELETE (the member's check-ins are deleted too: cascade delete)
    public async Task DeleteAsync(int id)
    {
        using var db = new AppDbContext();
        var member = await db.Members.FindAsync(id);
        if (member is null) return;
        db.Members.Remove(member);
        await db.SaveChangesAsync();
    }
}