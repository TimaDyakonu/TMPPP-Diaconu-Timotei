using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.Builder;

public class Builder_DrinkBuilder : Builder_IDrinkBuilder
{
    private Prototype_Drink? _drink;

    public List<string> Log { get; } = new();

    public void Reset()
    {
        _drink = new Prototype_Drink();
        Log.Clear();
        Log.Add("Reset(): создан новый объект продукта (Drink).");
    }

    public void SetBase(Prototype_Drink drink)
    {
        _drink = drink;
        Log.Add($"SetBase(): базовый напиток = {drink.BaseType}.");
    }

    public void SetSize(string size)
    {
        Ensure();
        _drink!.Size = size;
        Log.Add($"SetSize(): размер = {size}.");
    }

    public void AddMilk()
    {
        Ensure();
        _drink!.HasMilk = true;
        Log.Add("AddMilk(): добавлено молоко (+15₽).");
    }

    public void AddSyrup()
    {
        Ensure();
        _drink!.HasSyrup = true;
        Log.Add("AddSyrup(): добавлен сироп (+25₽).");
    }

    public void SetPrice(decimal price)
    {
        Ensure();
        _drink!.PriceRub = price;
        Log.Add($"SetPrice(): итоговая цена = {price}₽.");
    }

    public Prototype_Drink GetResult()
    {
        Ensure();
        Log.Add("GetResult(): возвращаем готовый продукт.");
        return _drink!;
    }

    private void Ensure()
    {
        if (_drink == null)
            _drink = new Prototype_Drink();
    }
}