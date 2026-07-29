namespace Dsw2026Ej8.Problema1;

public class Product
{
    private string _description;

    public Product(string description)
    {
        _description = description;
    }

    public void SetDescription(string description)
    {
        _description = description;
    }

    public string GetDescription()
    {
        return _description;
    }
}