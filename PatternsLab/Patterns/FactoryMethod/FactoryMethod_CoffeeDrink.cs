using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.FactoryMethod;

// ConcreteProduct
public class FactoryMethod_CoffeeDrink : Prototype_Drink
{
    public FactoryMethod_CoffeeDrink()
    {
        BaseType = DrinkBaseType.Coffee;
    }
}