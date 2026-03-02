

namespace ComputerConfigurator
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        public static PrototypeRegistry Instance => _instance.Value;

        private readonly Dictionary<string, Computer> _prototypes = new();

        private PrototypeRegistry()
        {
            _prototypes["office"] = new OfficeComputerFactory().Construct();
            _prototypes["gaming"] = new GamingComputerFactory().Construct();
            _prototypes["home"] = new HomeComputerFactory().Construct();
        }

        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var proto))
                return proto.DeepCopy();   
            throw new ArgumentException($"Прототип {key} не найден");
        }
    }
}
