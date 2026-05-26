namespace HyperV
{
    public class VirtualMachine
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public VirtualMachineState State { get; set; }

        public VirtualMachine()
        {
            State = VirtualMachineState.Unknown;
        }

        public VirtualMachine(string id, string name, VirtualMachineState state) : this()
        {
            ID = id;
            Name = name;
            State = state;
        }
        public VirtualMachine(string id, string name, int state) : this()
        {
            ID = id;
            Name = name;
            State = (VirtualMachineState)state;
        }
    }
}