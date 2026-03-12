using System;

namespace PatternsLab.Patterns.Prototype;

public enum DrinkBaseType
{
    Coffee,
    Tea
}

public class Prototype_Drink : ICloneable
{
    private static int _globalId = 0;
    public int Id { get; private set; }
    public DrinkBaseType BaseType { get; set; }
    public string Size { get; set; } = "M"; // S/M/L

    public bool HasMilk { get; set; }
    public bool HasSyrup { get; set; }

    public decimal PriceRub { get; set; }

    public object Clone()
    {
        // создаём объект того же типа, что и исходный (CoffeeDrink/TeaDrink/и т.д.)
        var cloned = (Prototype_Drink)Activator.CreateInstance(GetType())!;
        
        cloned.BaseType = this.BaseType;
        cloned.Size = this.Size;
        cloned.HasMilk = this.HasMilk;
        cloned.HasSyrup = this.HasSyrup;
        cloned.PriceRub = this.PriceRub;

        return cloned;
    }

    public override string ToString()
    {
        
        var baseName = BaseType == DrinkBaseType.Coffee ? "Кофе" : "Чай";
        var milk = HasMilk ? " + молоко" : "";
        var syrup = HasSyrup ? " + сироп" : "";
        return $"#{Id}: {baseName} {Size}{milk}{syrup} (Цена: {PriceRub} L)";
    }
    public Prototype_Drink()
    {
        Id = ++_globalId;
    }
}
