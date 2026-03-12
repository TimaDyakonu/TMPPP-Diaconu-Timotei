using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.FactoryMethod;

// ConcreteCreator
public class FactoryMethod_CoffeeCreator : FactoryMethod_DrinkCreator
{
    public override Prototype_Drink Create()
        => new FactoryMethod_CoffeeDrink(); // ConcreteProduct
}