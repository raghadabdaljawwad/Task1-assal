using System;
using System.Collections.Generic;

class Product
{
    public string Name { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>();
        Console.WriteLine("Enter product details. Type 'done' as the name to finish.");

        while (true)
        {
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            if (name.ToLower() == "done")
                break;

            Console.Write("Enter product code: ");
            string code = Console.ReadLine();

            Console.Write("Enter product description: ");
            string description = Console.ReadLine();

            Console.Write("Enter product price: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Invalid input. Enter a valid price: ");
            }

            Product product = new Product
            {
                Name = name,
                Code = code,
                Description = description,
                Price = price
            };

            products.Add(product);
            Console.WriteLine("Product added!\n");
        }

        Console.WriteLine("\nAll products entered:");
        foreach (var p in products)
        {
            Console.WriteLine($"Name: {p.Name}, Code: {p.Code}, Description: {p.Description}, Price: {p.Price}");
        }

        Console.WriteLine("\nPress any key to exit.");
        Console.ReadKey();
    }
}
