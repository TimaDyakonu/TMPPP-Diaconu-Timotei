namespace PatternsLab.Patterns.AbstractFactory;

public class AbstractFactory_DarkPageStyle : AbstractFactory_IThemePageStyle
{
    public string Background => "#0b0f19";
    public string Text => "#f9fafb";
    public string Panel => "#111827";
}