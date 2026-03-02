

namespace ComputerConfigurator
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 5800X")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4070")
                .WithComponent("SSD 1 ТБ")
                .WithComponent("4K-монитор")
                .WithComponent("RGB-клавиатура")
                .Build();
        }
    }
}
