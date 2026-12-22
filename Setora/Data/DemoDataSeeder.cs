using Setora.Models;

namespace Setora.Data;

// Adds sample members the first time the app runs, so every screen has data to show
public static class DemoDataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Members.Any()) return;   // only when the table is empty

        DateTime today = DateTime.Today;

        db.Members.AddRange(
            CreateMember("Elif", "Demir", "0555 214 33 10", "elif.demir@example.com", new DateTime(1999, 4, 12), planId: 1, months: 1, joinedDaysAgo: 29, today),
            CreateMember("Arben", "Ramadani", "070 418 552", "arben.r@example.com", new DateTime(1996, 8, 3), planId: 2, months: 3, joinedDaysAgo: 88, today),
            CreateMember("Zeynep", "Kaya", "0544 120 88 64", null, new DateTime(2001, 1, 25), planId: 3, months: 12, joinedDaysAgo: 300, today),
            CreateMember("Can", "Ozturk", "0505 663 19 02", "can.ozturk@example.com", new DateTime(1998, 11, 9), planId: 2, months: 3, joinedDaysAgo: 6, today),
            CreateMember("Ana", "Stojanova", "071 233 905", "ana.s@example.com", new DateTime(2000, 6, 17), planId: 1, months: 1, joinedDaysAgo: 10, today),
            CreateMember("Burcu", "Aydin", "0533 471 20 57", null, new DateTime(1995, 3, 30), planId: 1, months: 1, joinedDaysAgo: 75, today),
            CreateMember("Emre", "Sahin", "0542 380 16 99", "emre.sahin@example.com", new DateTime(2002, 9, 5), planId: 1, months: 1, joinedDaysAgo: 95, today),
            CreateMember("Mert", "Yildiz", "0532 907 41 25", null, new DateTime(2003, 2, 14), planId: 3, months: 12, joinedDaysAgo: 20, today));

        db.SaveChanges();
    }

    // Adds sample check-ins for the last 7 days so the dashboard chart has data
    public static void SeedCheckIns(AppDbContext db)
    {
        if (db.CheckIns.Any()) return;

        var memberIds = db.Members.Select(m => m.Id).ToList();
        if (memberIds.Count == 0) return;

        var random = new Random(42);
        DateTime now = DateTime.Now;

        for (int daysAgo = 6; daysAgo >= 0; daysAgo--)
        {
            DateTime day = DateTime.Today.AddDays(-daysAgo);
            foreach (int id in memberIds)
            {
                if (random.NextDouble() > 0.6) continue;           // not everyone comes every day
                DateTime time = day.AddHours(random.Next(7, 22)).AddMinutes(random.Next(0, 60));
                if (time > now) continue;                           // no check-ins in the future
                db.CheckIns.Add(new CheckIn { MemberId = id, CheckInTime = time });
            }
        }
        db.SaveChanges();
    }

    private static Member CreateMember(string first, string last, string phone, string? email,
        DateTime birthDate, int planId, int months, int joinedDaysAgo, DateTime today)
    {
        DateTime joinDate = today.AddDays(-joinedDaysAgo);
        return new Member
        {
            FirstName = first,
            LastName = last,
            Phone = phone,
            Email = email,
            BirthDate = birthDate,
            JoinDate = joinDate,
            MembershipEndDate = joinDate.AddMonths(months),
            IsActive = true,
            PlanId = planId
        };
    }
}
