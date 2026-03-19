namespace ComputerConfiguratorApp;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        DemonstrateBuilderWithDirector();
        DemonstrateFactoryMethod();
        DemonstratePrototypeCopies();
        DemonstrateSingletonRegistry();

        Console.WriteLine("Демонстрация завершена.");
    }

    private static void DemonstrateBuilderWithDirector()
    {
        Console.WriteLine("ПАТТЕРН BUILDER + DIRECTOR");
        Console.WriteLine(new string('-', 60));

        var director = new ComputerDirector();
        Computer officePc = director.ConstructOfficeComputer(new ComputerBuilder());
        officePc.Display("Офисный ПК, созданный через Director и Builder");
    }

    private static void DemonstrateFactoryMethod()
    {
        Console.WriteLine("ПАТТЕРН FACTORY METHOD");
        Console.WriteLine(new string('-', 60));

        var factories = new Dictionary<string, IComputerFactory>
        {
            ["Офисный ПК"] = new OfficeComputerFactory(),
            ["Игровой ПК"] = new GamingComputerFactory(),
            ["Домашний ПК"] = new HomeComputerFactory()
        };

        foreach ((string title, IComputerFactory factory) in factories)
        {
            Computer computer = factory.Construct();
            computer.Display(title);
        }
    }

    private static void DemonstratePrototypeCopies()
    {
        Console.WriteLine("ПАТТЕРН PROTOTYPE");
        Console.WriteLine(new string('-', 60));

        Computer original = new GamingComputerFactory().Construct();
        Computer shallowCopy = original.ShallowCopy();
        Computer deepCopy = original.DeepCopy();

        shallowCopy.AdditionalComponents.Add("Дополнительный HDD 2 TB");
        deepCopy.AdditionalComponents.Add("Внешняя звуковая карта");

        original.Display("Оригинал после изменения shallowCopy");
        shallowCopy.Display("Поверхностная копия");
        deepCopy.Display("Глубокая копия");

        Console.WriteLine("Пояснение:");
        Console.WriteLine("После добавления элемента в shallowCopy список комплектующих изменился и у оригинала,");
        Console.WriteLine("так как была скопирована ссылка на один и тот же список.");
        Console.WriteLine("После изменения deepCopy оригинал не изменился, так как был создан новый список.");
        Console.WriteLine();
    }

    private static void DemonstrateSingletonRegistry()
    {
        Console.WriteLine("ПАТТЕРН SINGLETON");
        Console.WriteLine(new string('-', 60));

        PrototypeRegistry registry1 = PrototypeRegistry.Instance;
        PrototypeRegistry registry2 = PrototypeRegistry.Instance;

        Console.WriteLine($"ReferenceEquals(registry1, registry2): {ReferenceEquals(registry1, registry2)}");
        Console.WriteLine();

        Computer gamingClone = registry1.GetPrototype("gaming");
        gamingClone.RAM = 64;
        gamingClone.AdditionalComponents.Add("Механическая клавиатура");
        gamingClone.Display("Изменённый клон из реестра");

        Computer gamingCloneAgain = registry2.GetPrototype("gaming");
        gamingCloneAgain.Display("Повторно полученный прототип из реестра");

        Console.WriteLine("Повторный запрос вернул исходный прототип без изменений,");
        Console.WriteLine("потому что реестр отдаёт глубокую копию, а не сам объект из словаря.");
        Console.WriteLine();
    }
}
