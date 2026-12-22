namespace Setora.Models;

public class CheckIn
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public DateTime CheckInTime { get; set; } = DateTime.Now;
}
