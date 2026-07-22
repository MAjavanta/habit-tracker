using HabitTracker.Web.Models;
using MudBlazor;

namespace HabitTracker.Web.Services;

public class HabitService
{
    public List<Habit> Habits { get; } = new()
    {
        new Habit { Name = "Morning Routine", Icon = "🌅" },
        new Habit { Name = "Coding Practice", Icon = "💻" },
        new Habit { Name = "Evening Routine", Icon = "🌃" }
    };

    private List<HabitEntry> habitEntries = [];

    public bool IsDone(string habitId, DateOnly date) =>
        habitEntries.Any(entry =>
            entry.HabitId == habitId
            && entry.Date == date
            && entry.Done);

    public void SetDone(string habitId, DateOnly date, bool done)
    {
        var entry = habitEntries.FirstOrDefault(entry =>
            entry.HabitId == habitId
            && entry.Date == date);

        if (entry is null)
        {
            habitEntries.Add(new HabitEntry
            {
                HabitId = habitId,
                Date = date,
                Done = done
            });
        }
        else
        {
            entry.Done = done;
        }
    }
}