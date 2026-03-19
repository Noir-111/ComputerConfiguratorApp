using System.Text;

namespace ComputerConfiguratorApp;

public class Computer : ICloneable
{
    public string CPU { get; set; } = string.Empty;
    public int RAM { get; set; }
    public string GPU { get; set; } = string.Empty;
    public List<string> AdditionalComponents { get; set; } = new();

    public void Display(string title)
    {
        Console.WriteLine($"=== {title} ===");
        Console.WriteLine($"Процессор: {CPU}");
        Console.WriteLine($"Оперативная память: {RAM} ГБ");
        Console.WriteLine($"Видеокарта: {GPU}");
        Console.WriteLine("Дополнительные комплектующие: " +
                          (AdditionalComponents.Count == 0
                              ? "нет"
                              : string.Join(", ", AdditionalComponents)));
        Console.WriteLine();
    }

    public Computer ShallowCopy()
    {
        return (Computer)MemberwiseClone();
    }

    public Computer DeepCopy()
    {
        var copy = (Computer)MemberwiseClone();
        copy.AdditionalComponents = new List<string>(AdditionalComponents);
        return copy;
    }

    public object Clone()
    {
        return DeepCopy();
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        builder.Append($"CPU={CPU}, RAM={RAM} ГБ, GPU={GPU}, ");
        builder.Append("Доп. комплектующие=[");
        builder.Append(string.Join(", ", AdditionalComponents));
        builder.Append(']');
        return builder.ToString();
    }
}
