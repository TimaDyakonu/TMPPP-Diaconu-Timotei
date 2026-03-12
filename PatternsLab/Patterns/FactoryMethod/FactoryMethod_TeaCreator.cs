using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.FactoryMethod;

// ConcreteCreator
public class FactoryMethod_TeaCreator : FactoryMethod_DrinkCreator
{
    public override Prototype_Drink Create()
        => new FactoryMethod_TeaDrink(); // ConcreteProduct
}