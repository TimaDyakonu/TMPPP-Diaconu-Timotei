namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_LightThemeFactory : AbstractFactory_IThemeFactory
{
    public string Name => "Light";

    public AbstractFactory_IThemePageStyle CreateProductA() => new AbstractFactory_LightPageStyle();
    public AbstractFactory_IThemeButtonStyle CreateProductB() => new AbstractFactory_LightButtonStyle();
}