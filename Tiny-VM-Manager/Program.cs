using System.Diagnostics;
using System.Runtime.Versioning;
using System.Security.Principal;
using Tiny_VM_Manager.Helpers;

namespace Tiny_VM_Manager;

[SupportedOSPlatform("windows")]
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        WindowsHelper.WriteToLog("Starting Up - Init");

        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
        {
            if (!IsRunAsAdministrator())
                RunElevated();
        }
        else
            throw new Exception("App ss not running with administrator privileges. Please run it as administrator to access Hyper-V services.");

        if (!IsRunAsAdministrator())
        {
            WindowsHelper.WriteToLog("Starting Up - Error - Not running with administrator privileges!");
            throw new Exception("Tiny VM Manager is not running with administrator privileges. Please run it as administrator to access Hyper-V services.");
        }

        WindowsHelper.WriteToLog("Starting Up - Init Complete");
        Application.Run(new frmMain());
    }

    static bool IsRunAsAdministrator()
    {
        WindowsHelper.WriteToLog("Starting Up - Checking if running with administrator privileges.");
        using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
        {
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }

    static void RunElevated()
    {
        try
        {
            WindowsHelper.WriteToLog("Starting Up - Restarting with administrator privileges.");
            ProcessStartInfo proc = new ProcessStartInfo();
            proc.UseShellExecute = true;
            proc.FileName = Application.ExecutablePath;
            proc.WorkingDirectory = Environment.CurrentDirectory;
            proc.Verb = "runas";
            Process.Start(proc);
        }
        catch
        {
            return;
        }
        Application.Exit();
    }
}