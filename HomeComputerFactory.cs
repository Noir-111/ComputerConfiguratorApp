namespace ComputerConfiguratorApp;

public class HomeComputerFactory : IComputerFactory
{
    public Computer Construct()
    {
        return new ComputerBuilder()
            .WithCPU("Intel Core i5-12400")
            .WithRAM(16)
            .WithGPU("Intel UHD Graphics 730")
            .WithComponent("SSD 512 GB")
            .WithComponent("Wi-Fi адаптер")
            .WithComponent("Колонки")
            .Build();
    }
}
