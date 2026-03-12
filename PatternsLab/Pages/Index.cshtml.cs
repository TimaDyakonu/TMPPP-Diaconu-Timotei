using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PatternsLab.Patterns.AbstractFactory;
using PatternsLab.Patterns.Builder;
using PatternsLab.Patterns.FactoryMethod;
using PatternsLab.Patterns.Prototype;
using PatternsLab.Patterns.Singleton;

namespace PatternsLab.Pages;

public class IndexModel : PageModel
{
    // Поля формы
    public IReadOnlyList<string> BuildLog { get; private set; } = Array.Empty<string>();
    [BindProperty] public DrinkBaseType BaseType { get; set; } = DrinkBaseType.Coffee;
    [BindProperty] public string Size { get; set; } = "M";
    [BindProperty] public bool HasMilk { get; set; }
    [BindProperty] public bool HasSyrup { get; set; }

    // ===== Abstract Factory (Theme) state =====
    public static string StoredThemeName { get; set; } = "Light";

    public AbstractFactory_IThemePageStyle PageStyle { get; private set; } =
        new AbstractFactory_LightPageStyle();

    public AbstractFactory_IThemeButtonStyle ButtonStyle { get; private set; } =
        new AbstractFactory_LightButtonStyle();
    

    public string ThemeName { get; private set; } = "Light";

    // ===== Current drink =====
    public Prototype_Drink? CurrentDrink { get; private set; }

    // ===== Singleton Orders  =====
    public IReadOnlyList<Prototype_Drink> Orders => Singleton_OrderManager.Instance.Orders;
    public int OrdersCount => Orders.Count;

    public void OnGet()
    {
        ApplyTheme();
        CurrentDrink = Singleton_OrderManager.Instance.LastOrDefault();
        BuildLog = Array.Empty<string>();
    }

    // Create = создать НОВЫЙ напиток и добавить в историю (Singleton)
    public void OnPostCreate()
    {
        ApplyTheme();

        // 1) Factory Method: создаём базовый напиток
        FactoryMethod_DrinkCreator creator = BaseType switch
        {
            DrinkBaseType.Coffee => new FactoryMethod_CoffeeCreator(),
            DrinkBaseType.Tea => new FactoryMethod_TeaCreator(),
            _ => new FactoryMethod_CoffeeCreator()
        };

        var baseDrink = creator.Create();

        // 2) Builder + Director: собираем напиток
        var builder = new Builder_DrinkBuilder();
        var director = new Builder_DrinkDirector();

        var readyDrink = director.BuildCustom(builder, baseDrink, Size, HasMilk, HasSyrup);
        BuildLog = builder.Log.ToList();
        // 3) Singleton: сохраняем как новый заказ
        Singleton_OrderManager.Instance.Add(readyDrink);

        CurrentDrink = readyDrink;
    }

    // Clone = клонировать ПОСЛЕДНИЙ напиток (Prototype) и добавить как новый заказ (Singleton)
    public void OnPostClone()
    {
        ApplyTheme();

        var last = Singleton_OrderManager.Instance.LastOrDefault();
        if (last == null)
        {
            CurrentDrink = null;
            return;
        }

        var clone = (Prototype_Drink)last.Clone();
        clone.PriceRub += 1; // типо это отдельный объект

        Singleton_OrderManager.Instance.Add(clone);

        CurrentDrink = clone;
        BuildLog = new[] { "Prototype: Clone() — создана копия последнего напитка." };
    }

    // (Abstract Factory черн\бел)
    public void OnPostToggleTheme()
    {
        StoredThemeName = StoredThemeName == "Light" ? "Dark" : "Light";
        ApplyTheme();
        CurrentDrink = Singleton_OrderManager.Instance.LastOrDefault();
    }

    private void ApplyTheme()
    {
        AbstractFactory_IThemeFactory factory = StoredThemeName == "Dark"
            ? new AbstractFactory_DarkThemeFactory()
            : new AbstractFactory_LightThemeFactory();

        // Abstract Factory создаёт семейство: ProductA + ProductB
        PageStyle = factory.CreateProductA();
        ButtonStyle = factory.CreateProductB();
        ThemeName = factory.Name;
    }
}