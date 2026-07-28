using System.Text.Json;
using HabitTracker.Web.Models;
using Microsoft.JSInterop;

namespace HabitTracker.Web.Services;

public class HabitService(IJSRuntime ijsRuntime)
{
    private const string HABITS_STORAGE = "habit-storage";
    private const string ENTRIES_STORAGE = "habit-entries-storage";
    private readonly IJSRuntime ijsRuntime = ijsRuntime;

    public List<Habit> DefaultHabits { get; } =
    [
        new Habit { Id = "exercise", Name = "15 min exercise", Icon = "🏃‍➡️" },
    ];

    public List<Habit> Habits { get; private set; } = [];

    private List<HabitEntry> habitEntries = [];

    public bool IsInitialised { get; private set; }
    public async Task InitialiseAsync()
    {
        if (IsInitialised) return;

        Habits = await LoadOrDefaultAsync(HABITS_STORAGE, DefaultHabits);
        habitEntries = await LoadOrDefaultAsync(ENTRIES_STORAGE, new List<HabitEntry>());

        IsInitialised = true;
    }

    private async Task<List<T>> LoadOrDefaultAsync<T>(string key, List<T> fallback)
    {
        try
        {
            var json = await ijsRuntime.InvokeAsync<string?>("localStorage.getItem", key);
            if (!string.IsNullOrEmpty(json))
            {
                var saved = JsonSerializer.Deserialize<List<T>>(json);
                if (saved is not null) return saved;
            }
        }
        catch (JsonException) { }

        return fallback;
    }

    public async Task CreateHabitAsync(Habit habit)
    {
        Habits.Add(habit);
        var habitsJson = JsonSerializer.Serialize(Habits);
        await ijsRuntime.InvokeVoidAsync("localStorage.setItem", HABITS_STORAGE, habitsJson);
    }

    public async Task RemoveHabitAsync(string habitId)
    {
        Habits.RemoveAll(h => h.Id == habitId);
        var habitsJson = JsonSerializer.Serialize(Habits);
        await ijsRuntime.InvokeVoidAsync("localStorage.setItem", HABITS_STORAGE, habitsJson);
    }

    public bool IsDone(string habitId, DateOnly date) =>
        habitEntries.Any(entry =>
            entry.HabitId == habitId
            && entry.Date == date
            && entry.Done);

    public async Task SetDoneAsync(string habitId, DateOnly date, bool done)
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
        var entriesJson = JsonSerializer.Serialize(habitEntries);
        await ijsRuntime.InvokeVoidAsync("localStorage.setItem", ENTRIES_STORAGE, entriesJson);
    }
}