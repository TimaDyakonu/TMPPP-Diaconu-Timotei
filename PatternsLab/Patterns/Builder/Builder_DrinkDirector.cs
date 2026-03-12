using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.Builder;

public class Builder_DrinkDirector
{
    public Prototype_Drink BuildCustom(
        Builder_IDrinkBuilder builder,
        Prototype_Drink baseDrink,
        string size,
        bool milk,
        bool syrup)
    {
        builder.Reset();
        builder.SetBase(baseDrink);
        builder.SetSize(size);

        if (milk) builder.AddMilk();
        if (syrup) builder.AddSyrup();

        var price = CalcPriceWithLog(builder.Log, baseDrink.BaseType, size, milk, syrup);
        builder.SetPrice(price);

        return builder.GetResult();
    }

    private static decimal CalcPriceWithLog(
        List<string> log,
        DrinkBaseType baseType,
        string size,
        bool milk,
        bool syrup)
    {
        decimal basePrice = baseType == DrinkBaseType.Coffee ? 120 : 90;
        log.Add($"Price: базовая цена за {baseType} = {basePrice}₽.");

        decimal sizeAdd = size switch
        {
            "S" => 0,
            "M" => 20,
            "L" => 40,
            _ => 20
        };
        log.Add($"Price: надбавка за размер {size} = {sizeAdd}₽.");

        decimal addons = 0;
        if (milk) addons += 15;
        if (syrup) addons += 25;
        log.Add($"Price: добавки = {addons}₽.");

        var total = basePrice + sizeAdd + addons;
        log.Add($"Price: total = {basePrice} + {sizeAdd} + {addons} = {total}₽.");

        return total;
    }
}