namespace Tiny_VM_Manager.Models;

public class VMSchedule
{
    public string VMName { get; set; } = string.Empty;
    public bool Enabled { get; set; } = false;
    public List<DayOfWeek> Days { get; set; } = new();
    public int StartHour { get; set; } = 8;
}