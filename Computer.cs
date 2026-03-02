

namespace ComputerConfigurator
{
    public class Computer
    {
        public string CPU { get; set; } = "";
        public int RAM { get; set; }
        public string GPU { get; set; } = "";
        public List<string> AdditionalComponents { get; set; } = new List<string>();

        public void Display()
        {
            Console.WriteLine("=== Конфигурация компьютера ===");
            Console.WriteLine($"Процессор: {CPU}");
            Console.WriteLine($"ОЗУ: {RAM} ГБ");
            Console.WriteLine($"Видеокарта: {GPU}");
            Console.WriteLine($"Дополнительно: {string.Join(", ", AdditionalComponents)}");
            Console.WriteLine("================================\n");
        }

        public Computer ShallowCopy() => (Computer)MemberwiseClone();

        public Computer DeepCopy()
        {
            Computer clone = (Computer)MemberwiseClone();
            clone.AdditionalComponents = new List<string>(AdditionalComponents);
            return clone;
        }
    }
}
