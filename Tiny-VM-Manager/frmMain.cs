using HyperV;
using System.Diagnostics;
using System.Runtime.Versioning;
using Tiny_VM_Manager.Helpers;
using Tiny_VM_Manager.Managers;
using Timer = System.Windows.Forms.Timer;

namespace Tiny_VM_Manager;

[SupportedOSPlatform("windows")]
public partial class frmMain : Form
{
    private readonly WMIManager _wmiManager = new WMIManager();
    private readonly WindowsHelper _winHelper = new WindowsHelper();
    private readonly ScheduleManager _scheduleManager = new ScheduleManager();
    private readonly Timer _scheduleTimer = new Timer();

    private string System32Dir = Environment.GetFolderPath(Environment.SpecialFolder.System);

    public frmMain()
    {
        WindowsHelper.WriteToLog("Form - Init");
        InitializeComponent();

        // Check schedules immediately on startup (handles "app started after fire time" case)
        CheckSchedules();

        _scheduleTimer.Interval = 60_000;
        _scheduleTimer.Tick += (_, _) => CheckSchedules();
        _scheduleTimer.Start();

        UpdateTrayVMs();
    }

    private void CheckSchedules()
    {
        var due = _scheduleManager.GetDueSchedules(DateTime.Now);
        foreach (var schedule in due)
        {
            WindowsHelper.WriteToLog($"Schedule - Starting VM '{schedule.VMName}' (scheduled at {schedule.StartHour}).");
            try
            {
                _wmiManager.StartVM(schedule.VMName);
            }
            catch (Exception ex)
            {
                WindowsHelper.WriteToLog($"Schedule - Failed to start VM '{schedule.VMName}': {ex.Message}");
            }
        }
    }

    private void frmMain_Shown(object sender, EventArgs e)
    {
        WindowsHelper.WriteToLog("Form - Shown. Hiding...");
        this.Hide();
    }

    private void icoTray_MouseClick(object sender, MouseEventArgs e)
    {
        WindowsHelper.WriteToLog("Form - Tray Icon Clicked.");
        UpdateTrayVMs();
    }

    private void mnuTreyExit_Click(object sender, EventArgs e)
    {
        _scheduleTimer.Stop();
        icoTray.Dispose();
        icoTray = null;
        WindowsHelper.WriteToLog("Form - Exitting...");
        this.Close();
    }

    private void mnuTreyVMMSClick_Click(object sender, EventArgs e)
    {
        try
        {
            ProcessStartInfo proc = new ProcessStartInfo
            {
                UseShellExecute = true,
                FileName = System32Dir + "\\virtmgmt.msc",
                WorkingDirectory = System32Dir,
                Verb = "runas"
            };
            Process.Start(proc);
        }
        catch (Exception ex)
        {
            ShowErrorMessage(ex);
        }
    }

    private void mnuTreySchedules_Click(object sender, EventArgs e)
    {
        using var frm = new frmSchedule(_wmiManager, _scheduleManager);
        frm.ShowDialog(this);
    }

    private void mnuTreyStartUp_Click(object sender, EventArgs e)
    {
        var item = (ToolStripMenuItem)sender;
        item.Checked = !item.Checked;
    }

    private void mnuTreyStartUp_CheckStateChanged(object sender, EventArgs e)
    {
        try
        {
            var item = (ToolStripMenuItem)sender;
            WindowsHelper.WriteToLog("Form - Updating Start Up State to " + (item.Checked ? "ON" : "OFF"));
            _winHelper.SetStartupState(item.Checked);
        }
        catch (Exception ex)
        {
            ShowErrorMessage(ex);
        }
    }

    private void UpdateTrayVMs()
    {
        WindowsHelper.WriteToLog("Form - Updating Tray Icons");
        mnuTreyVM.DropDownItems.Clear();

        List<VirtualMachine> vms = _wmiManager.ListVirtualMachines();
        var items = new ToolStripMenuItem[vms.Count];
        for (int i = 0; i < items.Length; i++)
        {
            VirtualMachine vm = vms[i];
            items[i] = new ToolStripMenuItem
            {
                Name = "VM" + i,
                Text = vm.Name
            };
            items[i].DropDownItems.AddRange(BuildVMDropDownMenu(vm.State));
        }

        mnuTreyVM.DropDownItems.AddRange(items);

        string titleCount = vms.Count > 0
            ? $" ({vms.Count(x => x.State == VirtualMachineState.Running)}/{vms.Count})"
            : "";

        this.Text = "Tiny VM Monitor" + titleCount;
        icoTray.Text = this.Text;
        mnuTreyVM.Text = "Virtual Machines" + titleCount;

        mnuTreyStartUp.Checked = _winHelper.GetStartUpState();
        WindowsHelper.WriteToLog($"Form - Tray updated (VMs{titleCount} | StartUp: {(mnuTreyStartUp.Checked ? "ON" : "OFF")}).");
    }

    private void mnuTreyVMStart_Click(object sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem item)
            return;

        if (!string.IsNullOrWhiteSpace(item.OwnerItem?.Text))
            _wmiManager.StartVM(item.OwnerItem.Text);
    }

    private void mnuTreyVMStop_Click(object sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem item)
            return;

        if (!string.IsNullOrWhiteSpace(item.OwnerItem?.Text))
            _wmiManager.StopVM(item.OwnerItem.Text);
    }

    private void mnuTreyVMConnect_Click(object sender, EventArgs e)
    {
        try
        {
            if (sender is not ToolStripMenuItem item) return;

            VirtualMachine vm = _wmiManager.GetVirtualMachine(item.OwnerItem?.Text ?? string.Empty);

            ProcessStartInfo proc = new ProcessStartInfo
            {
                UseShellExecute = true,
                FileName = System32Dir + "\\vmconnect.exe",
                Arguments = $"localhost \"{vm.Name}\"",
                WorkingDirectory = System32Dir
            };
            Process.Start(proc);
        }
        catch (Exception ex)
        {
            ShowErrorMessage(ex);
        }
    }

    private ToolStripMenuItem[] BuildVMDropDownMenu(VirtualMachineState vmState)
    {
        var items = new List<ToolStripMenuItem>();

        if (vmState == VirtualMachineState.Running)
        {
            var itemConnect = new ToolStripMenuItem { Name = "Connect", Text = "Connect" };
            itemConnect.Click += mnuTreyVMConnect_Click;
            items.Add(itemConnect);

            var itemStop = new ToolStripMenuItem { Name = "Stop", Text = "Stop" };
            itemStop.Click += mnuTreyVMStop_Click;
            items.Add(itemStop);
        }
        else
        {
            var itemStart = new ToolStripMenuItem { Name = "Start", Text = "Start" };
            itemStart.Click += mnuTreyVMStart_Click;
            items.Add(itemStart);
        }

        return items.ToArray();
    }

    private void ShowErrorMessage(Exception ex)
    {
        WindowsHelper.WriteToLog(
            "Form - Error: " + ex.Message + Environment.NewLine +
            "Stack Trace: " + ex.StackTrace + Environment.NewLine);
        MessageBox.Show(ex.Message + " \r\nPlease try again.",
            "Tiny VM Manager - Error Occured", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}