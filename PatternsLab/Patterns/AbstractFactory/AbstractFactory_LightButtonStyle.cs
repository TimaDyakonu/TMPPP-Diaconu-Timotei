namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_LightButtonStyle : AbstractFactory_IThemeButtonStyle
{
    public string ButtonBackground => "#e5e7eb";
    public string ButtonText => "#111111";
    public string ButtonBorder => "#111111";
}