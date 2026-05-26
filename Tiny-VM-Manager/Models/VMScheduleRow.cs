namespace Tiny_VM_Manager;

public partial class frmSchedule
{
    private sealed class VMScheduleRow
    {
        public string VMName { get; }
        public Panel Panel { get; }
        public CheckBox ChkEnabled { get; }
        public CheckBox[] DayCheckBoxes { get; }
        public ComboBox HourPicker { get; }

        public VMScheduleRow(string vmName, Panel panel, CheckBox chkEnabled, CheckBox[] dayCheckBoxes, ComboBox hourPicker)
        {
            VMName = vmName;
            Panel = panel;
            ChkEnabled = chkEnabled;
            DayCheckBoxes = dayCheckBoxes;
            HourPicker = hourPicker;
        }
    }
}