namespace Orders;
using Customers;
using Products;

public class Order
{
    private Customer _customer;
    private List<Product> _products = new List<Product>();
    public Order(Customer customer, List<Product> products)
    {
        _customer = customer;
        _products = products;
    }
    public string GetTotal()
    {
        decimal subtotal = 0;
        foreach (Product product in _products)
        {
            subtotal+=product.GetPrice();
        }
        decimal shipping = 35m;
        if (_customer.LivesInUSA())
        {
            shipping = 5m;
        }
        return $"Subtotal: ${subtotal}\nShipping: ${shipping}\nTotal: ${subtotal+shipping}";
    }
    public string GetShippingLabel()
    {
        return $"{_customer.GetName()}\n{_customer.GetAddress()}";
    }
    public string GetPackingList()
    {
        string bofa = "";
        foreach (Product product in _products)
        {
            bofa+=$"x{product.GetCount()} : {product.GetId()} - {product.GetName()}\n";
        }
        return bofa;
    }
}