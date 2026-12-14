using System;
using Products;
using Customers;
using Addresses;
using Orders;

class Program
{
    static void Main(string[] args)
    {
        //Just population stuff
        Customer customer1 = new Customer("Tyler Bahen",new Address("1234 Home St","Temecula","California","United States"));
        List<Product> items1 = [
            new Product("MTG Booster Pack","MG1",5.25m,5),
            new Product("Diet Coke 24-pack","DK2",18.50m,1),
            new Product("Juicy Couture Sweatpants", "JC0", 99m, 1)
        ];
        Customer customer2 = new Customer("John Doe",new Address("5678 House Ln","Kensington","Prince Edward Island","Canada"));
        List<Product> items2 = [
            new Product("Maple Syrup", "CA1", 8.99m, 1),
            new Product("Hockey Puck", "CA0", 4.99m, 3)
        ];

        //Actually do the final stuff
        List<Order> orders = [
            new Order(customer1,items1),
            new Order(customer2,items2)
        ];
        foreach (Order order in orders)
        {
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetPackingList());
            Console.WriteLine(order.GetTotal());
            Console.WriteLine();
        }
    }
}