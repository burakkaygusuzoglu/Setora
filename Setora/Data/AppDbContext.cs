using Microsoft.EntityFrameworkCore;
using Setora.Models;

namespace Setora.Data;

public class AppDbContext : DbContext
{
    // Each DbSet is a table in the database
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipPlan> Plans => Set<MembershipPlan>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();

    // The SQLite file lives in the app's own data folder
    public static string DbPath =>
        Path.Combine(FileSystem.AppDataDirectory, "setora.db");

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // SQLite has no full decimal support, so the price is stored as double
        modelBuilder.Entity<MembershipPlan>()
            .Property(p => p.Price)
            .HasConversion<double>();

        // Member -> Plan: a plan that still has members cannot be deleted
        modelBuilder.Entity<Member>()
            .HasOne(m => m.Plan)
            .WithMany(p => p.Members)
            .HasForeignKey(m => m.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // CheckIn -> Member: deleting a member also deletes their check-ins
        modelBuilder.Entity<CheckIn>()
            .HasOne(c => c.Member)
            .WithMany(m => m.CheckIns)
            .HasForeignKey(c => c.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed data: three plans that exist when the app runs for the first time
        modelBuilder.Entity<MembershipPlan>().HasData(
            new MembershipPlan { Id = 1, Name = "Monthly", DurationInMonths = 1, Price = 1500, Description = "Standard 1-month membership" },
            new MembershipPlan { Id = 2, Name = "Quarterly", DurationInMonths = 3, Price = 4000, Description = "3-month membership" },
            new MembershipPlan { Id = 3, Name = "Annual", DurationInMonths = 12, Price = 14000, Description = "12-month membership" });
    }
}
