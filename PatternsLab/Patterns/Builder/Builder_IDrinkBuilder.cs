using PatternsLab.Patterns.Prototype;

namespace PatternsLab.Patterns.Builder;

public interface Builder_IDrinkBuilder
{
    List<string> Log { get; }

    void Reset();
    void SetBase(Prototype_Drink drink);

    void SetSize(string size);
    void AddMilk();
    void AddSyrup();

    void SetPrice(decimal price);

    Prototype_Drink GetResult();
}