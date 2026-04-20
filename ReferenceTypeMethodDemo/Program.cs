using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("ReferenceTypeMethodDemo");
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("A reference type parameter copies the reference, not the whole object.");
        Console.WriteLine();

        // product is a local reference variable in Main.
        // It points to a Product object that lives on the heap.
        Product product = new Product { Name = "Notebook", Price = 49.99m };

        PrintProduct("Before the method call in Main", product);
        Console.WriteLine();

        UpdateProduct(product);

        Console.WriteLine();
        PrintProduct("After the method call in Main", product);
        Console.WriteLine("The object changed because both references pointed to the same heap object.");
        Console.WriteLine();

        Console.WriteLine("Recap:");
        Console.WriteLine("Passing a reference type to a method copies the reference.");
        Console.WriteLine("The method can still modify the shared object through that copied reference.");
    }

    private static void UpdateProduct(Product product)
    {
        Console.WriteLine("Inside UpdateProduct:");
        PrintProduct("At the start of the method", product);
        Console.WriteLine("The parameter is a copy of the reference, but it still points to the same Product object.");

        product.Name = "Notebook - Sale Price";
        product.Price = 39.99m;

        PrintProduct("After changing the object inside the method", product);
    }

    private static void PrintProduct(string label, Product product)
    {
        Console.WriteLine($"{label}: Name = {product.Name}, Price = {product.Price}");
    }
}

internal class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
