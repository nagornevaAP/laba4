

namespace ComputerConfigurator
{
    public class ComputerBuilder
    {
        private readonly Computer _computer = new Computer();

        public ComputerBuilder WithCPU(string cpu) { _computer.CPU = cpu; return this; }
        public ComputerBuilder WithRAM(int ram) { _computer.RAM = ram; return this; }
        public ComputerBuilder WithGPU(string gpu) { _computer.GPU = gpu; return this; }
        public ComputerBuilder WithComponent(string component) { _computer.AdditionalComponents.Add(component); return this; }

        public Computer Build() => _computer;
    }
}
