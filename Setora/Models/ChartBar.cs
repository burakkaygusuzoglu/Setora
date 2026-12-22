namespace Setora.Models;

// One bar in a dashboard chart (not stored in the database)
public class ChartBar
{
    public string Label { get; set; } = string.Empty;
    public int Value { get; set; }
    public double Size { get; set; }   // bar height or width in pixels
}
