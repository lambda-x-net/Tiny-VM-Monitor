using HyperV;
using System.Runtime.Versioning;

namespace Tiny_VM_Manager.Managers;

[SupportedOSPlatform("windows")]
public class WMIManager
{
    private VMMS _vmms;

    public WMIManager()
    {
        _vmms = new VMMS();
    }

    public List<VirtualMachine> ListVirtualMachines()
    {
        return _vmms.GetVirtualMachines().OrderBy(x => x.State).ThenBy(x => x.Name).ToList();
    }

    public VirtualMachine GetVirtualMachine(string name)
    {
        return _vmms.GetVirtualMachine(name);
    }

    public bool StartVM(string vmName)
    {
        VirtualMachineState state = _vmms.GetVirtualMachineState(vmName);

        if (state != VirtualMachineState.Running)
            _vmms.StartVirtualMachine(vmName);

        state = _vmms.GetVirtualMachineState(vmName);
        return state == VirtualMachineState.Running || state == VirtualMachineState.Starting;
    }

    public bool StopVM(string vmName)
    {
        VirtualMachineState state = _vmms.GetVirtualMachineState(vmName);

        if (state == VirtualMachineState.Running)
            _vmms.ShutDownVirtualMachine(vmName);

        state = _vmms.GetVirtualMachineState(vmName);
        return state != VirtualMachineState.Running;
    }
}
