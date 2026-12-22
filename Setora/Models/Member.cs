namespace Setora.Models;

public class Member
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime BirthDate { get; set; }
    public DateTime JoinDate { get; set; } = DateTime.Today;
    public DateTime MembershipEndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Every member belongs to one plan (foreign key)
    public int PlanId { get; set; }
    public MembershipPlan? Plan { get; set; }

    // One member can have many check-ins (one-to-many)
    public List<CheckIn> CheckIns { get; set; } = new();

    // Calculated properties: not stored in the database, only used in the UI
    public string FullName => $"{FirstName} {LastName}";
    public bool IsExpired => MembershipEndDate.Date < DateTime.Today;
    public string StatusText => IsExpired ? "Expired" : (IsActive ? "Active" : "Inactive");

    // Shown in pickers, e.g. on the Check-ins page
    public override string ToString() => $"{FullName} · {Phone}";
}
