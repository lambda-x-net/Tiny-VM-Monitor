using HyperV;
using System.Runtime.Versioning;
using Tiny_VM_Manager.Managers;
using Tiny_VM_Manager.Models;

namespace Tiny_VM_Manager;

[SupportedOSPlatform("windows")]
public partial class frmSchedule : Form
{
    private const int ColEnabled = 8;
    private const int ColVMName = 32;
    private const int ColMon = 200;
    private const int ColTue = 235;
    private const int ColWed = 270;
    private const int ColThu = 305;
    private const int ColFri = 340;
    private const int ColSat = 375;
    private const int ColSun = 410;
    private const int ColTime = 448;
    private const int RowHeight = 34;

    private static readonly DayOfWeek[] DayOrder =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    private static readonly int[] DayXs = { ColMon, ColTue, ColWed, ColThu, ColFri, ColSat, ColSun };

    private static readonly string[] HourLabels = Enumerable.Range(0, 24).Select(h => new DateTime(2000, 1, 1, h, 0, 0).ToString("h:00 tt")).ToArray();

    private readonly WMIManager _wmiManager;
    private readonly ScheduleManager _scheduleManager;
    private readonly List<VMScheduleRow> _rows = new();

    public frmSchedule(WMIManager wmiManager, ScheduleManager scheduleManager)
    {
        InitializeComponent();
        _wmiManager = wmiManager;
        _scheduleManager = scheduleManager;

        BuildHeader();
        LoadVMRows();
    }

    private void BuildHeader()
    {
        (string Text, int X)[] headers =
        {
            ("On",       ColEnabled),
            ("VM Name",  ColVMName),
            ("Mon",      ColMon),
            ("Tue",      ColTue),
            ("Wed",      ColWed),
            ("Thu",      ColThu),
            ("Fri",      ColFri),
            ("Sat",      ColSat),
            ("Sun",      ColSun),
            ("Start At", ColTime),
        };

        foreach (var (text, x) in headers)
        {
            pnlHeader.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, 6),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font(Font, FontStyle.Bold)
            });
        }
    }

    private void LoadVMRows()
    {
        var existingSchedules = _scheduleManager.LoadSchedules()
            .ToDictionary(s => s.VMName, StringComparer.OrdinalIgnoreCase);

        List<VirtualMachine> vms;
        try { vms = _wmiManager.ListVirtualMachines(); }
        catch { vms = new List<VirtualMachine>(); }

        int y = 4;
        foreach (var vm in vms)
        {
            existingSchedules.TryGetValue(vm.Name, out VMSchedule? existing);
            VMScheduleRow row = BuildVMRow(vm.Name, existing, y);
            _rows.Add(row);
            pnlVMs.Controls.Add(row.Panel);
            y += RowHeight;
        }

        pnlVMs.AutoScrollMinSize = new Size(0, y + 4);
    }

    private VMScheduleRow BuildVMRow(string vmName, VMSchedule? existing, int yOffset)
    {
        bool isEvenRow = _rows.Count % 2 == 0;

        var panel = new Panel
        {
            Location = new Point(0, yOffset),
            Size = new Size(ClientSize.Width, RowHeight),
            BackColor = isEvenRow ? SystemColors.Window : SystemColors.Control
        };

        var chkEnabled = new CheckBox
        {
            Location = new Point(ColEnabled, 8),
            Checked = existing?.Enabled ?? false,
            AutoSize = true
        };

        var lblName = new Label
        {
            Text = vmName,
            Location = new Point(ColVMName, 9),
            Width = 165,
            AutoEllipsis = true
        };

        var dayCheckBoxes = new CheckBox[7];
        for (int i = 0; i < 7; i++)
        {
            bool isChecked = existing?.Days?.Contains(DayOrder[i]) ?? false;
            dayCheckBoxes[i] = new CheckBox
            {
                Location = new Point(DayXs[i], 8),
                Checked = isChecked,
                AutoSize = true
            };
            panel.Controls.Add(dayCheckBoxes[i]);
        }

        int savedHour = Math.Clamp(existing?.StartHour ?? 8, 0, 23);
        var hourPicker = new ComboBox
        {
            Location = new Point(ColTime, 6),
            Width = 95,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        hourPicker.Items.AddRange(HourLabels);
        hourPicker.SelectedIndex = savedHour;

        panel.Controls.AddRange(new Control[] { chkEnabled, lblName, hourPicker });

        return new VMScheduleRow(vmName, panel, chkEnabled, dayCheckBoxes, hourPicker);
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        var schedules = _rows.Select(row => new VMSchedule
        {
            VMName = row.VMName,
            Enabled = row.ChkEnabled.Checked,
            Days = Enumerable.Range(0, 7)
                                  .Where(i => row.DayCheckBoxes[i].Checked)
                                  .Select(i => DayOrder[i])
                                  .ToList(),
            StartHour = row.HourPicker.SelectedIndex   // index 0–23 == hour 0–23
        }).ToList();

        _scheduleManager.SaveSchedules(schedules);
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}