namespace HabitTracker.Web.Models;

public class HabitEntry
{
    public required string HabitId { get; set; }
    public DateOnly Date { get; set; }
    public bool Done { get; set; }

}