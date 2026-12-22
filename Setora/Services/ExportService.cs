using System.Text;
using System.Text.Json;
using Setora.Models;

namespace Setora.Services;

// The data written to / read from JSON (plan is stored by name, not by id)
public record MemberTransferDto(string FirstName, string LastName, string Phone, string? Email,
    DateTime BirthDate, DateTime JoinDate, DateTime MembershipEndDate, bool IsActive, string PlanName);

// CSV / JSON export and JSON import of members
public class ExportService
{
    private readonly MemberService _memberService;
    private readonly PlanService _planService;

    public ExportService(MemberService memberService, PlanService planService)
    {
        _memberService = memberService;
        _planService = planService;
    }

    // Exported files are saved to the user's Documents folder
    private static string ExportFolder => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    public async Task<string> ExportCsvAsync(IEnumerable<Member> members)
    {
        var sb = new StringBuilder();
        sb.AppendLine("FirstName,LastName,Phone,Email,BirthDate,JoinDate,EndDate,Plan,Status");
        foreach (var m in members)
        {
            sb.AppendLine(string.Join(",",
                Csv(m.FirstName), Csv(m.LastName), Csv(m.Phone), Csv(m.Email),
                m.BirthDate.ToString("yyyy-MM-dd"), m.JoinDate.ToString("yyyy-MM-dd"),
                m.MembershipEndDate.ToString("yyyy-MM-dd"), Csv(m.Plan?.Name), m.StatusText));
        }

        string path = Path.Combine(ExportFolder, $"Setora_members_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
        return path;
    }

    public async Task<string> ExportJsonAsync(IEnumerable<Member> members)
    {
        var data = members.Select(m => new MemberTransferDto(
            m.FirstName, m.LastName, m.Phone, m.Email, m.BirthDate, m.JoinDate,
            m.MembershipEndDate, m.IsActive, m.Plan?.Name ?? string.Empty)).ToList();

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        string path = Path.Combine(ExportFolder, $"Setora_members_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        await File.WriteAllTextAsync(path, json, Encoding.UTF8);
        return path;
    }

    // Returns how many members were added and how many were skipped
    public async Task<(int Added, int Skipped)> ImportJsonAsync(string filePath)
    {
        string json = await File.ReadAllTextAsync(filePath);
        var items = JsonSerializer.Deserialize<List<MemberTransferDto>>(json) ?? new();
        var plans = await _planService.GetAllAsync();

        int added = 0, skipped = 0;
        foreach (var item in items)
        {
            var plan = plans.FirstOrDefault(p => p.Name.Equals(item.PlanName, StringComparison.OrdinalIgnoreCase));
            if (plan is null || string.IsNullOrWhiteSpace(item.FirstName) || string.IsNullOrWhiteSpace(item.LastName))
            {
                skipped++;
                continue;
            }

            await _memberService.AddAsync(new Member
            {
                FirstName = item.FirstName,
                LastName = item.LastName,
                Phone = item.Phone,
                Email = item.Email,
                BirthDate = item.BirthDate,
                JoinDate = item.JoinDate,
                MembershipEndDate = item.MembershipEndDate,
                IsActive = item.IsActive,
                PlanId = plan.Id
            });
            added++;
        }
        return (added, skipped);
    }

    // Wraps a value in quotes if it contains a comma or quote (CSV rule)
    private static string Csv(string? value)
    {
        value ??= string.Empty;
        return value.Contains(',') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}