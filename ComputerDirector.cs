namespace ComputerConfiguratorApp;

public class ComputerDirector
{
    public Computer ConstructOfficeComputer(ComputerBuilder builder)
    {
        return builder
            .WithCPU("Intel Core i3-12100")
            .WithRAM(8)
            .WithGPU("Integrated Graphics")
            .WithComponent("SSD 256 GB")
            .WithComponent("Клавиатура")
            .WithComponent("Мышь")
            .Build();
    }

    public Computer ConstructGamingComputer(ComputerBuilder builder)
    {
        return builder
            .WithCPU("AMD Ryzen 7 7800X3D")
            .WithRAM(32)
            .WithGPU("NVIDIA GeForce RTX 4070 Super")
            .WithComponent("SSD 1 TB")
            .WithComponent("Система жидкостного охлаждения")
            .WithComponent("Блок питания 850W")
            .Build();
    }

    public Computer ConstructHomeComputer(ComputerBuilder builder)
    {
        return builder
            .WithCPU("Intel Core i5-12400")
            .WithRAM(16)
            .WithGPU("Intel UHD Graphics 730")
            .WithComponent("SSD 512 GB")
            .WithComponent("Wi-Fi адаптер")
            .WithComponent("Колонки")
            .Build();
    }
}
