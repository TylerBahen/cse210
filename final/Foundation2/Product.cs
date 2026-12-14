namespace Products;

public class Product
{
    private string _name;
    private string _id;
    private decimal _ppu;
    private int _count;
    public Product(string name, string id, decimal ppu, int count)
    {
        _name = name;
        _id = id;
        _ppu = ppu;
        _count = count;
    }
    public decimal GetPrice()
    {
        return _ppu*_count;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetId()
    {
        return _id;
    }
    public int GetCount()
    {
        return _count;
    }
    public decimal GetPricePerUnit()
    {
        return _ppu;
    }
}