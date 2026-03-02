namespace ComputerConfigurator
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ №4 — ПОРОЖДАЮЩИЕ ПАТТЕРНЫ\n");

            Console.WriteLine("1. Создание ЧЕРЕЗ СТРОИТЕЛЯ в Main:");
            var custom = new ComputerBuilder()
                .WithCPU("Custom Intel i7")
                .WithRAM(32)
                .WithGPU("Custom RTX")
                .WithComponent("Жидкостное охлаждение")
                .Build();
            custom.Display();

            // Прототип + Singleton
            Console.WriteLine("2. Прототип + Singleton:");
            var registry = PrototypeRegistry.Instance;

            var original = registry.GetPrototype("gaming");
            var shallow = original.ShallowCopy();
            var deep = original.DeepCopy();

            deep.AdditionalComponents.Add("RGB-подсветка");    

            Console.WriteLine("Оригинал:");
            original.Display();

            Console.WriteLine("Shallow копия:");
            shallow.Display();

            Console.WriteLine("Deep копия:");
            deep.Display();

            Console.WriteLine("Singleton проверка (должно быть True): " +
                ReferenceEquals(registry, PrototypeRegistry.Instance));
        }
    }
}
