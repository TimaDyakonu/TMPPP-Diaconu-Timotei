using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.FactoryMethod;

// ConcreteProduct
public class FactoryMethod_TeaDrink : Prototype_Drink
{
    public FactoryMethod_TeaDrink()
    {
        BaseType = DrinkBaseType.Tea;
    }
}