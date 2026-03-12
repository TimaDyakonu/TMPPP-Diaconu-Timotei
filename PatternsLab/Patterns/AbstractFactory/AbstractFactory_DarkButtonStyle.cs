namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_DarkButtonStyle : AbstractFactory_IThemeButtonStyle
{
    public string ButtonBackground => "#1f2937";
    public string ButtonText => "#f9fafb";
    public string ButtonBorder => "#f9fafb";
}