namespace PatternsLab.Patterns.AbstractFactory;

public interface AbstractFactory_IThemeFactory
{
    AbstractFactory_IThemePageStyle CreateProductA();
    AbstractFactory_IThemeButtonStyle CreateProductB();
    string Name { get; }
}