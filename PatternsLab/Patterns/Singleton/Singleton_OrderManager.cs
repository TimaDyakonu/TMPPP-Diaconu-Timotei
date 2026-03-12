using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.Singleton;

public class Singleton_OrderManager
{
    private static Singleton_OrderManager? _instance;
    public static Singleton_OrderManager Instance => _instance ??= new Singleton_OrderManager();

    private Singleton_OrderManager() { }

    public List<Prototype_Drink> Orders { get; } = new();

    public void Add(Prototype_Drink drink) => Orders.Add(drink);

    public Prototype_Drink? LastOrDefault() => Orders.Count == 0 ? null : Orders[^1];

    public void ReplaceLast(Prototype_Drink drink)
    {
        if (Orders.Count == 0) Orders.Add(drink);
        else Orders[^1] = drink;
    }
}