namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_LightPageStyle : AbstractFactory_IThemePageStyle
{
    public string Background => "#ffffff";
    public string Text => "#111111";
    public string Panel => "#f3f4f6";
}