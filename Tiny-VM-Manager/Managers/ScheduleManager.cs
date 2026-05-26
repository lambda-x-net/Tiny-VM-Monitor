using System.Runtime.Versioning;
using System.Text.Json;
using Tiny_VM_Manager.Models;

namespace Tiny_VM_Manager.Managers;

[SupportedOSPlatform("windows")]
public class ScheduleManager
{
    // Persists "VMName → last date started (yyyy-MM-dd)" across app restarts.
    // If the VM was already started today (by this app), it won't be started again
    // even if the app is restarted after the scheduled hour.
    private static readonly string StateFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vmschedules_state.json");
    private static readonly string SchedulesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vmschedules.json");

    public List<VMSchedule> LoadSchedules()
    {
        if (!File.Exists(SchedulesFilePath))
            return new();

        try
        {
            var json = File.ReadAllText(SchedulesFilePath);
            return JsonSerializer.Deserialize<List<VMSchedule>>(json) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public void SaveSchedules(List<VMSchedule> schedules)
    {
        var json = JsonSerializer.Serialize(schedules, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SchedulesFilePath, json);
    }

    private Dictionary<string, string> LoadState()
    {
        if (!File.Exists(StateFilePath))
            return new(StringComparer.OrdinalIgnoreCase);

        try
        {
            var json = File.ReadAllText(StateFilePath);
            var raw = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            return raw == null
                ? new(StringComparer.OrdinalIgnoreCase)
                : new(raw, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new(StringComparer.OrdinalIgnoreCase);
        }
    }

    private void SaveState(Dictionary<string, string> state)
    {
        try
        {
            var json = JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(StateFilePath, json);
        }
        catch { /* ignore */ }
    }

    public List<VMSchedule> GetDueSchedules(DateTime now)
    {
        var due   = new List<VMSchedule>();
        var state = LoadState();
        var today = now.ToString("yyyy-MM-dd");
        var stateChanged = false;

        foreach (var schedule in LoadSchedules())
        {
            if (!schedule.Enabled) continue;
            if (!schedule.Days.Contains(now.DayOfWeek)) continue;
            if (now.Hour < schedule.StartHour) continue;

            if (state.TryGetValue(schedule.VMName, out string? lastDate) && lastDate == today)
                continue;

            state[schedule.VMName] = today;
            stateChanged = true;
            due.Add(schedule);
        }

        if (stateChanged)
            SaveState(state);

        return due;
    }
}
