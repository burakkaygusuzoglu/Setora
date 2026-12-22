namespace Setora.Models;

public class MembershipPlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationInMonths { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }

    // One plan can have many members (one-to-many)
    public List<Member> Members { get; set; } = new();

    // Shows the plan name in pickers and lists
    public override string ToString() => Name;
}
