

namespace ComputerConfigurator
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i5-12400")
                .WithRAM(16)
                .WithGPU("NVIDIA GTX 1660")
                .WithComponent("Wi-Fi адаптер")
                .WithComponent("Колонки")
                .Build();
        }
    }
}
