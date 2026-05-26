using Microsoft.PowerShell;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Runtime.Versioning;

namespace Tiny_VM_Manager.Helpers;

[SupportedOSPlatform("windows")]
public class PowerShellHelper
{
    private string WinDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
    public PowerShellHelper() { }

    private Collection<PSObject> RunPowerShellCommand(string command)
    {
        InitialSessionState initialSessionState = InitialSessionState.CreateDefault();
        initialSessionState.ImportPSModule(new[] { WinDir + "\\SysWOW64\\WindowsPowerShell\\v1.0\\Modules\\Hyper-V\\Hyper-V.psd1", "C:\\Windows\\System32\\WindowsPowerShell\\v1.0\\Modules\\Hyper-V\\Hyper-V.psd1" });
        initialSessionState.ExecutionPolicy = ExecutionPolicy.Unrestricted;

        using Runspace runspace = RunspaceFactory.CreateRunspace(initialSessionState);
        runspace.Open();

        using PowerShell powerShell = PowerShell.Create(runspace);

        powerShell.AddScript(command);
        var psOutput = powerShell.Invoke();

        if (powerShell.Streams?.Error?.Count > 0)
        {
            throw powerShell.Streams.Error.Select(x => x.Exception).FirstOrDefault() ?? new Exception("Unknown error occured while running the PS command.");
        }

        return psOutput;
    }

    public bool CheckHyperVInstall()
    {
        Collection<PSObject> psOutput = RunPowerShellCommand("Get-Module -ListAvailable -Name hyper-v");
        return psOutput.Any(x => x != null);
    }

    public IList<string> GetVirtualMachineIPs(string name)
    {
        List<string> ips = new List<string>();
        Collection<PSObject> psOutput = RunPowerShellCommand("Get-VM '" + name + "' | SELECT -ExpandProperty networkadapters | select vmname, macaddress, switchname, ipaddresses");
        PSMemberInfo? members = psOutput.FirstOrDefault()?.Members["ipaddresses"];
        if (members == null)
            return [];

        return ((string[])members.Value ?? []).ToList();
    }
}