namespace ComputerConfiguratorApp;

public class OfficeComputerFactory : IComputerFactory
{
    public Computer Construct()
    {
        return new ComputerBuilder()
            .WithCPU("Intel Core i3-12100")
            .WithRAM(8)
            .WithGPU("Integrated Graphics")
            .WithComponent("SSD 256 GB")
            .WithComponent("Клавиатура")
            .WithComponent("Мышь")
            .Build();
    }
}
