namespace ThePurchaseCalculator;

public class Category
{
    private string _name;
    private string _type;

    public string Name => _name;
    public string Type => _type;

    public Category(string name, string type)
    {
        _name = name;
        _type = type;
    }

    public void UpdateCategory(string name, string type)
    {
        _name = name;
        _type = type;
    }

    public override string ToString()
    {
        return $"{Name} ({Type})";
    }
}