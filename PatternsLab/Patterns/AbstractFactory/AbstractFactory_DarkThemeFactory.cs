namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_DarkThemeFactory : AbstractFactory_IThemeFactory
{
    public string Name => "Dark";

    public AbstractFactory_IThemePageStyle CreateProductA() => new AbstractFactory_DarkPageStyle();
    public AbstractFactory_IThemeButtonStyle CreateProductB() => new AbstractFactory_DarkButtonStyle();
}