namespace ComputerConfiguratorApp;

public sealed class PrototypeRegistry
{
    private static readonly Lazy<PrototypeRegistry> _instance =
        new(() => new PrototypeRegistry());

    private readonly Dictionary<string, Computer> _prototypes;

    private PrototypeRegistry()
    {
        _prototypes = new Dictionary<string, Computer>(StringComparer.OrdinalIgnoreCase)
        {
            ["office"] = new OfficeComputerFactory().Construct(),
            ["gaming"] = new GamingComputerFactory().Construct(),
            ["home"] = new HomeComputerFactory().Construct()
        };
    }

    public static PrototypeRegistry Instance => _instance.Value;

    public Computer GetPrototype(string key)
    {
        if (!_prototypes.TryGetValue(key, out Computer? prototype))
        {
            throw new ArgumentException($"Прототип с ключом '{key}' не найден.");
        }

        return prototype.DeepCopy();
    }
}
