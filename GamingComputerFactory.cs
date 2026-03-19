namespace ComputerConfiguratorApp;

public class GamingComputerFactory : IComputerFactory
{
    public Computer Construct()
    {
        return new ComputerBuilder()
            .WithCPU("AMD Ryzen 7 7800X3D")
            .WithRAM(32)
            .WithGPU("NVIDIA GeForce RTX 4070 Super")
            .WithComponent("SSD 1 TB")
            .WithComponent("Система жидкостного охлаждения")
            .WithComponent("Блок питания 850W")
            .Build();
    }
}
